using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Schedule;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>
/// Who of a group attends the classes of a subgroup. Subgroups may differ from subject to subject, so
/// the list belongs to the assignment. A faculty permission covers the faculty's groups; "own" the
/// classes a teacher gives.
/// </summary>
public class SubgroupService(
    AppDbContext db,
    ScheduleLock scheduleLock,
    IValidator<SubgroupListRequest> validator,
    ICurrentAccess current)
{
    public async Task<SubgroupListDto> GetAsync(int assignmentId, CancellationToken cancellationToken)
    {
        var assignment = await AssignmentAsync(assignmentId, cancellationToken);
        var itemId = assignment.CurriculumItemId;
        var groupId = assignment.GroupId;
        var loadType = assignment.LoadType;

        var students = await db.Students.AsNoTracking()
            .Where(s => s.Enrollments.Any(e => e.GroupId == groupId && e.ExpelledOn == null))
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
            .Select(s => new SubgroupStudentDto(
                s.Id,
                (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim(),
                s.Subgroups
                    .Where(x => x.TeachingAssignment.CurriculumItemId == itemId
                        && x.TeachingAssignment.GroupId == groupId
                        && x.TeachingAssignment.LoadType == loadType)
                    .Select(x => x.TeachingAssignment.Subgroup)
                    .FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return new SubgroupListDto(
            assignment.Id, assignment.Subgroup!.Value, await CanEditAsync(assignmentId, cancellationToken), students);
    }

    public async Task<SubgroupListDto> SaveAsync(
        int assignmentId, SubgroupListRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            // Or two requests of the same moment could put a student into both subgroups.
            await scheduleLock.AcquireAsync(cancellationToken);
            var assignment = await AssignmentAsync(assignmentId, cancellationToken);
            var ids = request.StudentIds.ToList();
            var groupId = assignment.GroupId;
            var inGroup = await db.Enrollments
                .Where(e => e.GroupId == groupId && e.ExpelledOn == null)
                .Select(e => e.StudentId)
                .ToListAsync(cancellationToken);
            if (ids.Except(inGroup).Any())
            {
                throw FieldError.For("StudentIds", "Не все указанные студенты учатся в этой группе");
            }

            await EnsureNotInOtherAsync(assignment, ids, cancellationToken);

            var existing = await db.SubgroupStudents
                .Where(x => x.TeachingAssignmentId == assignmentId)
                .ToListAsync(cancellationToken);
            // Those who have left the group stay, so that the journals of past pairs keep them.
            db.RemoveRange(existing.Where(x => inGroup.Contains(x.StudentId) && !ids.Contains(x.StudentId)));
            db.AddRange(ids.Except(existing.Select(x => x.StudentId))
                .Select(id => new SubgroupStudent { StudentId = id, TeachingAssignmentId = assignmentId }));

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetAsync(assignmentId, cancellationToken);
    }

    /// <summary>
    /// Puts those of the group who are in neither subgroup into one, alphabetically: the first half of
    /// the group into subgroup 1, the rest into subgroup 2. Nobody already there is moved.
    /// </summary>
    public async Task<SubgroupListDto> SplitAsync(int assignmentId, CancellationToken cancellationToken)
    {
        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            await scheduleLock.AcquireAsync(cancellationToken);
            var assignment = await AssignmentAsync(assignmentId, cancellationToken);
            var other = await AssignmentAsync(
                await OtherSubgroupIdAsync(assignment, cancellationToken), cancellationToken);
            var (first, second) = assignment.Subgroup == 1 ? (assignment, other) : (other, assignment);

            var groupId = assignment.GroupId;
            var students = await db.Students
                .Where(s => s.Enrollments.Any(e => e.GroupId == groupId && e.ExpelledOn == null))
                .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);
            var listed = await db.SubgroupStudents
                .Where(x => x.TeachingAssignmentId == first.Id || x.TeachingAssignmentId == second.Id)
                .ToListAsync(cancellationToken);

            var half = (students.Count + 1) / 2;
            var inFirst = listed.Count(x => x.TeachingAssignmentId == first.Id && students.Contains(x.StudentId));
            foreach (var studentId in students.Except(listed.Select(x => x.StudentId)))
            {
                var target = inFirst < half ? first : second;
                inFirst += target == first ? 1 : 0;
                db.Add(new SubgroupStudent { StudentId = studentId, TeachingAssignmentId = target.Id });
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetAsync(assignmentId, cancellationToken);
    }

    private async Task<int> OtherSubgroupIdAsync(
        TeachingAssignment assignment, CancellationToken cancellationToken) =>
        await db.TeachingAssignments
            .Where(a => a.Id != assignment.Id
                && a.CurriculumItemId == assignment.CurriculumItemId
                && a.GroupId == assignment.GroupId
                && a.LoadType == assignment.LoadType
                && a.Subgroup != null)
            .Select(a => (int?)a.Id)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.Conflict(ErrorKeys.NoSecondSubgroup);

    private async Task EnsureNotInOtherAsync(
        TeachingAssignment assignment, List<int> ids, CancellationToken cancellationToken)
    {
        var taken = await db.SubgroupStudents
            .Where(x => ids.Contains(x.StudentId)
                && x.TeachingAssignmentId != assignment.Id
                && x.TeachingAssignment.CurriculumItemId == assignment.CurriculumItemId
                && x.TeachingAssignment.GroupId == assignment.GroupId
                && x.TeachingAssignment.LoadType == assignment.LoadType)
            .OrderBy(x => x.Student.LastName)
            .Select(x => (x.Student.LastName + " " + x.Student.FirstName + " " + x.Student.MiddleName).Trim())
            .ToListAsync(cancellationToken);

        if (taken.Count > 0)
        {
            throw FieldError.For("StudentIds",
                $"Уже в другой подгруппе, сначала уберите из неё: {string.Join(", ", taken)}");
        }
    }

    /// <summary>An assignment that is not covered looks as if it does not exist.</summary>
    private async Task<TeachingAssignment> AssignmentAsync(int id, CancellationToken cancellationToken)
    {
        var assignment = await Limit(db.TeachingAssignments.AsNoTracking(), current.Granted!)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw AppException.NotFound();

        return assignment.Subgroup is null ? throw AppException.Conflict(ErrorKeys.NoSubgroup) : assignment;
    }

    private async Task<bool> CanEditAsync(int id, CancellationToken cancellationToken) =>
        current.User?.Find(PermissionNames.GroupsManage) is { } access
        && await Limit(db.TeachingAssignments, access).AnyAsync(a => a.Id == id, cancellationToken);

    private IQueryable<TeachingAssignment> Limit(IQueryable<TeachingAssignment> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(a =>
            faculties.Contains(a.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (u.TeacherId == a.TeacherId || a.ScheduleEntries.Any(x => x.TeacherId == u.TeacherId))));
    }
}

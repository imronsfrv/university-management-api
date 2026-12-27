using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Schedule;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>
/// Assigning teachers. A faculty permission covers the assignments of the faculty's groups; "own"
/// covers those of the teacher.
/// </summary>
public class TeachingAssignmentService(
    AppDbContext db,
    IValidator<TeachingAssignmentRequest> validator,
    ICurrentAccess current,
    TeachingAssignmentRules rules,
    LectureStreams streams,
    ScheduleHandover handover)
    : ResourceService<TeachingAssignment, TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest>(
        db, validator, current)
{
    protected override string ManagePermission => PermissionNames.AssignmentsManage;

    protected override Expression<Func<TeachingAssignment, TeachingAssignmentDto>> Projection =>
        a => new TeachingAssignmentDto(
            a.Id,
            a.CurriculumItemId,
            a.CurriculumItem.CurriculumId,
            a.CurriculumItem.SubjectId,
            a.CurriculumItem.Subject.Name,
            a.GroupId,
            a.Group.Name,
            a.TeacherId,
            (a.Teacher.LastName + " " + a.Teacher.FirstName + " " + a.Teacher.MiddleName).Trim(),
            a.LoadType,
            a.Subgroup,
            a.Stream,
            a.CurriculumItem.Semester,
            a.SemesterId,
            a.Semester.AcademicYearId,
            a.Semester.AcademicYear.Name,
            a.Semester.Number,
            new CurriculumHours(
                a.CurriculumItem.LectureHours,
                a.CurriculumItem.PracticeHours,
                a.CurriculumItem.SeminarHours,
                a.CurriculumItem.LabHours,
                a.CurriculumItem.ConsultationHours,
                a.CurriculumItem.CreditHours,
                a.CurriculumItem.ExamHours,
                a.CurriculumItem.RatingHours,
                a.CurriculumItem.OtherHours,
                a.CurriculumItem.SelfStudyHours).Of(a.LoadType));

    protected override SortMap<TeachingAssignment> Sorting { get; } =
        new SortMap<TeachingAssignment>(defaultSort: "subjectName")
            .Add("subjectName", a => a.CurriculumItem.Subject.Name)
            .Add("groupName", a => a.Group.Name)
            .Add("teacherName", a => a.Teacher.LastName + " " + a.Teacher.FirstName);

    protected override IQueryable<TeachingAssignment> Limit(
        IQueryable<TeachingAssignment> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = Access.User!.UserId;
        var users = Db.Users;
        return query.Where(a =>
            faculties.Contains(a.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId && u.TeacherId == a.TeacherId));
    }

    protected override IQueryable<TeachingAssignment> Filter(
        IQueryable<TeachingAssignment> query, TeachingAssignmentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(a => a.CurriculumItem.Subject.Name.Contains(search)
                || a.Group.Name.Contains(search)
                || (a.Teacher.LastName + " " + a.Teacher.FirstName + " " + a.Teacher.MiddleName).Contains(search));
        }

        if (request.CurriculumItemId is { } itemId)
        {
            query = query.Where(a => a.CurriculumItemId == itemId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(a => a.GroupId == groupId);
        }

        if (request.TeacherId is { } teacherId)
        {
            query = query.Where(a => a.TeacherId == teacherId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(a => a.CurriculumItem.SubjectId == subjectId);
        }

        if (request.AcademicYearId is { } yearId)
        {
            query = query.Where(a => a.Semester.AcademicYearId == yearId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(a => a.SemesterId == semesterId);
        }

        return request.LoadType is { } type ? query.Where(a => a.LoadType == type) : query;
    }

    protected override void Apply(TeachingAssignment entity, TeachingAssignmentRequest request)
    {
        entity.CurriculumItemId = request.CurriculumItemId;
        entity.GroupId = request.GroupId;
        entity.TeacherId = request.TeacherId;
        entity.LoadType = request.LoadType;
        entity.Subgroup = request.Subgroup;
        entity.Stream = request.Stream;
    }

    protected override async Task CheckAsync(TeachingAssignment entity, CancellationToken cancellationToken)
    {
        await EnsureCanChangeAsync(entity, cancellationToken);
        await rules.ApplyAsync(entity, cancellationToken);

        var colleagues = await streams.MatchAsync(entity, cancellationToken);
        // A new teacher takes over the upcoming pairs too.
        var previousTeachers = colleagues.ToDictionary(a => a.Id, a => a.TeacherId);
        if (entity.Id != 0 && Db.Entry(entity).Property(a => a.TeacherId) is { IsModified: true } teacher)
        {
            previousTeachers[entity.Id] = teacher.OriginalValue;
        }

        // A stream has one lecturer, so the change reaches the other groups; all of them must be covered.
        var ids = colleagues.Select(a => a.Id).ToList();
        if (await Scope(Db.TeachingAssignments).CountAsync(a => ids.Contains(a.Id), cancellationToken) < ids.Count)
        {
            throw AppException.Forbidden();
        }

        foreach (var colleague in colleagues)
        {
            colleague.TeacherId = entity.TeacherId;
        }

        if (previousTeachers.Count > 0)
        {
            await handover.ApplyAsync(previousTeachers, entity.TeacherId, cancellationToken);
        }
    }

    /// <summary>The list of a subgroup goes with its assignment.</summary>
    protected override async Task RemoveDependentsAsync(
        TeachingAssignment entity, CancellationToken cancellationToken) =>
        Db.RemoveRange(await Db.SubgroupStudents
            .Where(x => x.TeachingAssignmentId == entity.Id)
            .ToListAsync(cancellationToken));

    /// <summary>Lessons, assessments and subgroup lists rely on what is taught and to whom.</summary>
    private async Task EnsureCanChangeAsync(TeachingAssignment entity, CancellationToken cancellationToken)
    {
        if (entity.Id == 0)
        {
            return;
        }

        var entry = Db.Entry(entity);
        var changed = entry.Property(a => a.CurriculumItemId).IsModified
            || entry.Property(a => a.GroupId).IsModified
            || entry.Property(a => a.LoadType).IsModified
            || entry.Property(a => a.Subgroup).IsModified;

        // The schedule joins the groups of a stream into one lecture.
        if (entry.Property(a => a.Stream).IsModified
            && await Db.ScheduleEntries.AnyAsync(s => s.TeachingAssignmentId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.AssignmentInUse);
        }

        if (changed
            && (await Db.ScheduleEntries.AnyAsync(s => s.TeachingAssignmentId == entity.Id, cancellationToken)
                || await Db.Assessments.AnyAsync(a => a.TeachingAssignmentId == entity.Id, cancellationToken)
                || await Db.SubgroupStudents.AnyAsync(
                    x => x.TeachingAssignmentId == entity.Id, cancellationToken)))
        {
            throw AppException.Conflict(ErrorKeys.AssignmentInUse);
        }
    }
}

using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Structure;

/// <summary>
/// A faculty permission covers the groups of that faculty. "Own" covers the groups a teacher
/// teaches and the current group of a student.
/// </summary>
public class GroupService(AppDbContext db, IValidator<GroupRequest> validator, ICurrentAccess current)
    : ResourceService<Group, GroupDto, GroupQuery, GroupRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.GroupsManage;

    protected override Expression<Func<Group, GroupDto>> Projection => g => new GroupDto(
        g.Id,
        g.Name,
        g.SpecialtyId,
        g.Specialty.Code,
        g.Specialty.Name,
        g.Specialty.DepartmentId,
        g.Specialty.Department.Name,
        g.Specialty.Department.FacultyId,
        g.Specialty.Department.Faculty.Name,
        g.EducationTypeId,
        g.EducationType.Name,
        g.StudyForm,
        g.Course,
        g.AdmissionYear);

    protected override SortMap<Group> Sorting { get; } = new SortMap<Group>()
        .Add("name", g => g.Name)
        .Add("course", g => g.Course)
        .Add("admissionYear", g => g.AdmissionYear)
        .Add("specialtyName", g => g.Specialty.Name)
        .Add("facultyName", g => g.Specialty.Department.Faculty.Name);

    protected override IQueryable<Group> Limit(IQueryable<Group> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = Access.User!.UserId;
        var users = Db.Users;
        return query.Where(g =>
            faculties.Contains(g.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (g.TeachingAssignments.Any(a => a.TeacherId == u.TeacherId)
                    || g.ScheduleEntries.Any(s => s.TeacherId == u.TeacherId)
                    || g.Enrollments.Any(e => e.StudentId == u.StudentId && e.ExpelledOn == null))));
    }

    protected override IQueryable<Group> Filter(IQueryable<Group> query, GroupQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(g => g.Name.Contains(request.Search));
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(g => g.Specialty.Department.FacultyId == facultyId);
        }

        if (request.DepartmentId is { } departmentId)
        {
            query = query.Where(g => g.Specialty.DepartmentId == departmentId);
        }

        if (request.SpecialtyId is { } specialtyId)
        {
            query = query.Where(g => g.SpecialtyId == specialtyId);
        }

        if (request.EducationTypeId is { } educationTypeId)
        {
            query = query.Where(g => g.EducationTypeId == educationTypeId);
        }

        if (request.StudyForm is { } studyForm)
        {
            query = query.Where(g => g.StudyForm == studyForm);
        }

        if (request.Course is { } course)
        {
            query = query.Where(g => g.Course == course);
        }

        return request.AdmissionYear is { } year ? query.Where(g => g.AdmissionYear == year) : query;
    }

    protected override void Apply(Group entity, GroupRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.SpecialtyId = request.SpecialtyId;
        entity.EducationTypeId = request.EducationTypeId;
        entity.StudyForm = request.StudyForm;
        entity.Course = request.Course;
        entity.AdmissionYear = request.AdmissionYear;
    }

    /// <summary>These three pick the curriculum, by which teachers are already assigned.</summary>
    protected override async Task CheckAsync(Group entity, CancellationToken cancellationToken)
    {
        if (entity.Id == 0)
        {
            return;
        }

        var entry = Db.Entry(entity);
        var moved = entry.Property(g => g.SpecialtyId).IsModified
            || entry.Property(g => g.AdmissionYear).IsModified
            || entry.Property(g => g.StudyForm).IsModified;

        if (moved && await Db.TeachingAssignments.AnyAsync(a => a.GroupId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.GroupHasAssignments);
        }
    }
}

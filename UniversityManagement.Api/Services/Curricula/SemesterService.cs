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
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

public class SemesterService(AppDbContext db, IValidator<SemesterRequest> validator, ICurrentAccess current)
    : ResourceService<Semester, SemesterDto, SemesterQuery, SemesterRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.DictionariesManage;

    protected override Expression<Func<Semester, SemesterDto>> Projection => s => new SemesterDto(
        s.Id, s.AcademicYearId, s.AcademicYear.Name, s.Number, s.StartDate, s.EndDate);

    protected override SortMap<Semester> Sorting { get; } = new SortMap<Semester>()
        .Add("startDate", s => s.StartDate);

    protected override IQueryable<Semester> Filter(IQueryable<Semester> query, SemesterQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(s => s.AcademicYear.Name.Contains(request.Search));
        }

        return request.AcademicYearId is { } yearId ? query.Where(s => s.AcademicYearId == yearId) : query;
    }

    protected override void Apply(Semester entity, SemesterRequest request)
    {
        entity.AcademicYearId = request.AcademicYearId;
        entity.Number = request.Number;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
    }

    protected override async Task CheckAsync(Semester semester, CancellationToken cancellationToken)
    {
        await EnsureCanMoveAsync(semester, cancellationToken);
        await EnsureScheduleFitsAsync(semester, cancellationToken);

        var year = await Db.AcademicYears.AsNoTracking()
            .FirstOrDefaultAsync(y => y.Id == semester.AcademicYearId, cancellationToken);

        // A missing year is reported by the reference check on saving.
        if (year is not null && (semester.StartDate < year.StartDate || semester.EndDate > year.EndDate))
        {
            throw FieldError.For("StartDate", "Семестр должен быть внутри дат учебного года");
        }

        // The first semester ends before the second one starts.
        if (await Db.Semesters.AnyAsync(
            s => s.Id != semester.Id && s.AcademicYearId == semester.AcademicYearId
                && (s.Number < semester.Number && s.EndDate >= semester.StartDate
                    || s.Number > semester.Number && s.StartDate <= semester.EndDate),
            cancellationToken))
        {
            throw FieldError.For("StartDate", "Даты пересекаются с другим семестром этого года");
        }
    }

    /// <summary>Scheduled pairs stay inside the semester and keep their study week numbers.</summary>
    private async Task EnsureScheduleFitsAsync(Semester semester, CancellationToken cancellationToken)
    {
        if (semester.Id == 0)
        {
            return;
        }

        var start = semester.StartDate;
        var end = semester.EndDate;
        var oldStart = Db.Entry(semester).Property(s => s.StartDate).OriginalValue;
        var renumbered = StudyWeeks.Monday(start) != StudyWeeks.Monday(oldStart);

        if (await Db.ScheduleEntries.AnyAsync(
            e => e.TeachingAssignment.SemesterId == semester.Id && (renumbered || e.Date < start || e.Date > end),
            cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.SemesterHasSchedule);
        }
    }

    /// <summary>Assignments rely on which semester of which year this is; the dates may still change.</summary>
    private async Task EnsureCanMoveAsync(Semester semester, CancellationToken cancellationToken)
    {
        if (semester.Id == 0)
        {
            return;
        }

        var entry = Db.Entry(semester);
        var moved = entry.Property(s => s.AcademicYearId).IsModified || entry.Property(s => s.Number).IsModified;

        if (moved && await Db.TeachingAssignments.AnyAsync(a => a.SemesterId == semester.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.SemesterHasAssignments);
        }
    }
}

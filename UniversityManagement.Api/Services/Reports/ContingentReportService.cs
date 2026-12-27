using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>The students who are in groups today; a dean sees only their faculties.</summary>
public class ContingentReportService(AppDbContext db, ICurrentAccess current, UniversityCalendar calendar)
{
    public async Task<ContingentDto> GetAsync(ContingentQuery query, CancellationToken cancellationToken)
    {
        current.EnsureNotOnlyOwn();
        var access = current.Granted!;
        var all = access.All;
        var faculties = access.FacultyIds;
        var facultyId = query.FacultyId;

        var counts = await db.Enrollments
            .Where(e => e.ExpelledOn == null
                && (all || faculties.Contains(e.Group.Specialty.Department.FacultyId))
                && (facultyId == null || e.Group.Specialty.Department.FacultyId == facultyId))
            .GroupBy(e => new
            {
                e.Group.Specialty.Department.FacultyId,
                FacultyName = e.Group.Specialty.Department.Faculty.Name,
                e.Group.Course,
                e.GroupId,
                e.Group.StudyForm,
                e.Student.Gender,
                Status = e.Student.Status.Key
            })
            .Select(g => new Part(
                g.Key.FacultyId, g.Key.FacultyName, g.Key.Course, g.Key.GroupId,
                g.Key.StudyForm, g.Key.Gender, g.Key.Status, g.Count()))
            .ToListAsync(cancellationToken);

        return new ContingentDto(
            calendar.Today,
            counts
                .GroupBy(p => (p.FacultyId, p.FacultyName))
                .OrderBy(f => f.Key.FacultyName, StringComparer.Ordinal)
                .Select(faculty => new ContingentFacultyDto(
                    faculty.Key.FacultyId,
                    faculty.Key.FacultyName,
                    faculty
                        .GroupBy(p => p.Course)
                        .OrderBy(c => c.Key)
                        .Select(course => new ContingentCourseDto(course.Key, FiguresOf(course.ToList())))
                        .ToList(),
                    FiguresOf(faculty.ToList())))
                .ToList(),
            FiguresOf(counts));
    }

    private static ContingentFiguresDto FiguresOf(IReadOnlyCollection<Part> parts)
    {
        return new ContingentFiguresDto(
            parts.Select(p => p.GroupId).Distinct().Count(),
            Count(_ => true),
            Count(p => p.Status == StudentStatusKey.Studying),
            Count(p => p.Status == StudentStatusKey.AcademicLeave),
            Count(p => p.Gender == Gender.Male),
            Count(p => p.Gender == Gender.Female),
            Count(p => p.StudyForm == StudyForm.FullTime),
            Count(p => p.StudyForm == StudyForm.Mixed),
            Count(p => p.StudyForm == StudyForm.Extramural));

        int Count(Func<Part, bool> matches) => parts.Where(matches).Sum(p => p.Count);
    }

    private sealed record Part(
        int FacultyId,
        string FacultyName,
        byte Course,
        int GroupId,
        StudyForm StudyForm,
        Gender Gender,
        StudentStatusKey Status,
        int Count);
}

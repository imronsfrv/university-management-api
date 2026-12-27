using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Tests.Infrastructure;

public static class TestCurricula
{
    /// <summary>A subject with lectures in the curriculum of the group, not yet saved.</summary>
    public static async Task<CurriculumItem> NewItemAsync(AppDbContext context, Group group)
    {
        var curriculum = await context.Curricula.FirstOrDefaultAsync(c => c.SpecialtyId == group.SpecialtyId
                && c.AdmissionYear == group.AdmissionYear && c.StudyForm == group.StudyForm)
            ?? new Curriculum
            {
                Name = "План",
                SpecialtyId = group.SpecialtyId,
                AdmissionYear = group.AdmissionYear!.Value,
                StudyForm = group.StudyForm
            };

        return new CurriculumItem
        {
            Curriculum = curriculum,
            Subject = new Subject { Name = Guid.NewGuid().ToString("N")[..12] },
            ControlFormId = await context.ControlForms.Where(f => f.Name == "Экзамен").Select(f => f.Id).SingleAsync(),
            Semester = 1,
            LectureHours = 30
        };
    }

    /// <summary>The academic year starting in this calendar year, with both semesters; made once.</summary>
    public static async Task EnsureYearAsync(TestDatabase database, int startYear)
    {
        await using var context = database.CreateContext();
        if (await context.AcademicYears.AnyAsync(y => y.StartDate == new DateOnly(startYear, 9, 1)))
        {
            return;
        }

        var year = new AcademicYear
        {
            Name = $"{startYear}/{startYear + 1}",
            StartDate = new DateOnly(startYear, 9, 1),
            EndDate = new DateOnly(startYear + 1, 6, 30)
        };
        year.Semesters.Add(new Semester
        {
            Number = 1, StartDate = year.StartDate, EndDate = new DateOnly(startYear, 12, 30)
        });
        year.Semesters.Add(new Semester
        {
            Number = 2, StartDate = new DateOnly(startYear + 1, 2, 1), EndDate = year.EndDate
        });
        context.Add(year);
        await context.SaveChangesAsync();
    }
}

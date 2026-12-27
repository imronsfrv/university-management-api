using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>The hours teachers are assigned to by the curricula.</summary>
public class PlannedHours(AppDbContext db)
{
    /// <returns>The hours of each of the teachers, also of those without any.</returns>
    public async Task<IReadOnlyDictionary<int, TeachingLoadHours>> OfAsync(
        IQueryable<Teacher> teachers, int yearId, byte? semesterNumber, CancellationToken cancellationToken)
    {
        var rows = await db.TeachingAssignments.AsNoTracking()
            .Where(a => teachers.Any(t => t.Id == a.TeacherId)
                && a.Semester.AcademicYearId == yearId
                && (semesterNumber == null || a.Semester.Number == semesterNumber))
            .Select(a => new AssignedHours(
                a.TeacherId,
                a.SemesterId,
                a.CurriculumItem.SubjectId,
                a.LoadType,
                a.Stream,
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
                    a.CurriculumItem.SelfStudyHours).Of(a.LoadType)))
            .ToListAsync(cancellationToken);

        var assigned = rows.ToLookup(r => r.TeacherId);
        var ids = await teachers.Select(t => t.Id).ToListAsync(cancellationToken);
        return ids.ToDictionary(id => id, id => TeachingLoadCalculator.Sum(assigned[id].ToList()));
    }
}

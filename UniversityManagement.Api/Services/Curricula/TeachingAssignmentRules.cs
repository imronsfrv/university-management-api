using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>
/// What an assignment has to agree with: the curriculum of the group, the academic calendar and the
/// other assignments. It also sets the calendar semester.
/// </summary>
public class TeachingAssignmentRules(AppDbContext db)
{
    public async Task ApplyAsync(TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var item = await db.CurriculumItems.AsNoTracking()
            .Include(i => i.Curriculum)
            .FirstOrDefaultAsync(i => i.Id == assignment.CurriculumItemId, cancellationToken);
        var group = await db.Groups.AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == assignment.GroupId, cancellationToken);
        if (item is null || group is null)
        {
            throw AppException.BadRequest(ErrorKeys.RelatedNotFound);
        }

        var curriculum = item.Curriculum;
        if (curriculum.SpecialtyId != group.SpecialtyId
            || curriculum.AdmissionYear != group.AdmissionYear
            || curriculum.StudyForm != group.StudyForm)
        {
            throw FieldError.For("GroupId",
                "Учебный план не для этой группы: нужны те же специальность, год поступления и форма обучения");
        }

        var hours = new CurriculumHours(
            item.LectureHours, item.PracticeHours, item.SeminarHours, item.LabHours,
            item.ConsultationHours, item.CreditHours, item.ExamHours, item.RatingHours,
            item.OtherHours, item.SelfStudyHours);
        if (hours.Of(assignment.LoadType) == 0)
        {
            throw FieldError.For("LoadType", "В учебном плане у этого предмета нет таких часов");
        }

        assignment.SemesterId = await SemesterAsync(curriculum.AdmissionYear, item.Semester, cancellationToken);
        await EnsureNotTakenAsync(assignment, cancellationToken);
    }

    /// <summary>
    /// Semesters 1 and 2 of a curriculum fall into the academic year that starts in the year of
    /// admission, 3 and 4 into the next one, and so on.
    /// </summary>
    private async Task<int> SemesterAsync(short admissionYear, byte planSemester, CancellationToken cancellationToken)
    {
        var year = admissionYear + (planSemester - 1) / 2;
        var number = (planSemester - 1) % 2 + 1;
        var id = await db.Semesters
            .Where(s => s.AcademicYear.StartDate.Year == year && s.Number == number)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return id ?? throw FieldError.For("CurriculumItemId",
            $"Сначала заведите {number}-й семестр учебного года {year}/{year + 1}");
    }

    /// <summary>One kind of hours goes either to the whole group or to each subgroup once.</summary>
    private async Task EnsureNotTakenAsync(TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var subgroup = assignment.Subgroup;
        if (await db.TeachingAssignments.AnyAsync(
            a => a.Id != assignment.Id
                && a.CurriculumItemId == assignment.CurriculumItemId
                && a.GroupId == assignment.GroupId
                && a.LoadType == assignment.LoadType
                && (subgroup == null || a.Subgroup == null || a.Subgroup == subgroup),
            cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.LoadAlreadyAssigned);
        }
    }
}

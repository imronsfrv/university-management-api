using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Curricula;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>
/// Curricula up to the end of this academic year, and who teaches them in the semesters that have begun.
/// </summary>
public class CurriculumSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const byte StreamNumber = 1;

    // The groups of the first year at Факультет1 listen to the common lectures together.
    private static readonly int[] StreamSpecialties = [0, 1];

    private int _curricula;

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var forms = await session.RunAsync((AppDbContext db) =>
            db.ControlForms.ToDictionaryAsync(f => f.Name, f => f.Id, cancellationToken));

        foreach (var intake in university.StudyingGroups
            .GroupBy(g => (g.Specialty, g.AdmissionYear, g.StudyForm)).ToList())
        {
            var (specialty, admissionYear, studyForm) = intake.Key;
            var curriculumId = await session.CreateAsync<CurriculumDto, CurriculumQuery, CurriculumRequest>(
                new($"План{++_curricula}", university.SpecialtyIds[specialty], (short)admissionYear, studyForm),
                cancellationToken);

            var now = university.Calendar.PlanSemester(admissionYear);
            for (var semester = 1; semester <= now + now % 2; semester++)
            {
                for (var course = 0; course < TestCourses.All.Count; course++)
                {
                    var template = TestCourses.All[course];
                    var subject = TestCourses.Subject(specialty, semester, course);
                    var itemId = await session.CreateAsync<CurriculumItemDto, CurriculumItemQuery, CurriculumItemRequest>(
                        new(curriculumId, university.SubjectIds[subject], (byte)semester, forms[template.ControlForm],
                            TestCourses.HasCoursework(course, semester), template.Hours),
                        cancellationToken);
                    if (semester <= now)
                    {
                        await AssignAsync(itemId, intake.ToList(), semester, course, subject, cancellationToken);
                    }
                }
            }
        }

        await SplitAsync(cancellationToken);
    }

    /// <summary>One teacher gives all the hours of a subject, but the second subgroup has another one.</summary>
    private async Task AssignAsync(
        int itemId, List<TestGroup> groups, int semester, int course, int subject, CancellationToken cancellationToken)
    {
        var template = TestCourses.All[course];
        var teacher = Teacher(subject);
        foreach (var group in groups)
        {
            foreach (var type in template.Classes.Append(template.Control))
            {
                if (type == LoadType.Lab)
                {
                    await AddAsync(group, type, teacher, subgroup: 1);
                    await AddAsync(group, type, Teacher(subject + 1), subgroup: 2);
                }
                else
                {
                    await AddAsync(group, type, teacher, stream: type == LoadType.Lecture ? Stream(group, course) : null);
                }
            }
        }

        async Task AddAsync(TestGroup group, LoadType type, int teacherId, byte? subgroup = null, byte? stream = null)
        {
            var id = await session.CreateAsync<
                TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest>(
                new(itemId, group.Id, teacherId, type, subgroup, stream), cancellationToken);
            university.Assignments.Add(
                new TestAssignment(id, group, semester, course, type, subgroup, stream, teacherId));
        }
    }

    private async Task SplitAsync(CancellationToken cancellationToken)
    {
        foreach (var assignment in university.Assignments.Where(a => a.Subgroup == 1))
        {
            await session.RunAsync((SubgroupService service) =>
                service.SplitAsync(assignment.Id, cancellationToken));
        }
    }

    private int Teacher(int subject) => university.TeacherIds[subject % university.TeacherIds.Count];

    private byte? Stream(TestGroup group, int course) =>
        course == TestCourses.StreamCourse
        && group.AdmissionYear == university.Calendar.Year
        && StreamSpecialties.Contains(group.Specialty)
            ? StreamNumber
            : null;
}

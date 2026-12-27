using System.Net;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Grading;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Reports;

[Collection(nameof(DatabaseCollection))]
public class GradeReportTests(TestDatabase database) : GradingApiTest(database)
{
    [Fact]
    public async Task The_table_of_a_group_shows_last_attempts_and_empty_cells()
    {
        var (course, students, query) = await GradedAsync();

        var table = await GetAsync<GroupGradesDto>(course.Office, $"reports/groupGrades?{query}");
        var csv = await ReportAssert.CsvAsync(course.Office, $"reports/groupGrades/export?{query}");

        Assert.Equal((1, (byte)1, "2026/2027"), (table.Course, table.SemesterNumber, table.AcademicYearName));
        Assert.Equal([AssessmentKind.Final, AssessmentKind.Coursework], table.Subjects.Select(s => s.Kind));
        Assert.Equal(3, table.Students.Count);
        var retaken = table.Students.Single(s => s.StudentId == students[1].Id);
        Assert.Equal(((byte?)3, (byte)2), (retaken.Results[0]!.Score, retaken.Results[0]!.Attempt));
        Assert.Null(retaken.Results[1]);
        Assert.Equal(new GradeTotalsDto(1, 0, 1, 0, 0, 0, 1), table.Totals);
        Assert.Equal(table.Totals, table.Subjects[0].Totals);
        Assert.Contains("н/я", csv);
        Assert.DoesNotContain("Качество", csv);
        await ReportAssert.FilesAsync(course.Office, $"reports/groupGrades?{query}");
    }

    [Fact]
    public async Task The_groups_are_compared_within_a_faculty_and_a_course()
    {
        var (course, _, query) = await GradedAsync();
        var filter = query + $"&facultyId={await FacultyOfAsync(course.Group)}";

        var report = await GetAsync<GroupResultsDto>(course.Office, $"reports/groupResults?{filter}&course=1");
        var other = await GetAsync<GroupResultsDto>(course.Office, $"reports/groupResults?{filter}&course=2");

        var row = Assert.Single(report.Groups);
        Assert.Equal((course.Group.Id, 1), (row.GroupId, row.Course));
        Assert.Equal((4, 66.7, 50), (row.Totals.Average, row.Totals.SuccessPercent, row.Totals.QualityPercent));
        Assert.Equal(row.Totals, report.Totals);
        Assert.Empty(other.Groups);
        await ReportAssert.FilesAsync(course.Office, $"reports/groupResults?{filter}");
    }

    [Fact]
    public async Task The_record_book_has_only_passes_and_the_card_everything()
    {
        var (course, students, _) = await GradedAsync();

        var passed = await GetAsync<RecordBookDto>(course.Office, $"reports/students/{students[1].Id}/recordBook");
        var missed = await GetAsync<RecordBookDto>(course.Office, $"reports/students/{students[2].Id}/recordBook");
        var card = await GetAsync<GradeCardDto>(course.Office, $"reports/students/{students[1].Id}/gradeCard");
        var debtor = await GetAsync<GradeCardDto>(course.Office, $"reports/students/{students[2].Id}/gradeCard");

        var entry = Assert.Single(Assert.Single(passed.Semesters).Entries);
        Assert.Equal(((byte?)3, 90, "удовлетворительно"), (entry.Score, entry.Hours, entry.Result));
        Assert.Equal(course.Group.Name, passed.Student.GroupName);
        Assert.Empty(missed.Semesters);
        var taken = Assert.Single(Assert.Single(card.Semesters).Courses);
        Assert.Equal([2, 3], taken.Attempts.Select(a => (int)a.Score!));
        Assert.Equal(3, card.Totals.Average);
        Assert.Contains(debtor.Debts, d => d.Reason == AcademicDebtReason.Absent);
        await ReportAssert.FilesAsync(course.Office, $"reports/students/{students[1].Id}/recordBook");
        await ReportAssert.FilesAsync(course.Office, $"reports/students/{students[2].Id}/gradeCard");
    }

    [Fact]
    public async Task A_statement_is_downloaded_by_those_who_may_read_it()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        var blank = await ReportAssert.CsvAsync(course.Teacher, $"assessments/{exam.Id}/statement/export");
        await GradeAsync(course.Teacher, exam.Id, Mark(student, 5));

        await ReportAssert.FilesAsync(course.Teacher, $"assessments/{exam.Id}/statement");
        var csv = await ReportAssert.CsvAsync(course.Teacher, $"assessments/{exam.Id}/statement/export");
        var account = await AccountOfAsync(student.Id);
        var byStudent = await account.GetAsync($"/api/v1/assessments/{exam.Id}/statement/export?format=Pdf");
        var noFormat = await course.Teacher.GetAsync($"/api/v1/assessments/{exam.Id}/statement/export");
        var wrongFormat = await course.Teacher.GetAsync(
            $"/api/v1/assessments/{exam.Id}/statement/export?format=Docx");

        Assert.Contains($"1;{student.LastName} Фаррух;;", blank);
        Assert.Contains("5 (отлично)", csv);
        Assert.Equal(HttpStatusCode.NotFound, byStudent.StatusCode);
        await ResponseAssert.ProblemAsync(noFormat, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(wrongFormat, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_student_opens_only_their_own_record_book()
    {
        var (_, students, query) = await GradedAsync();
        var account = await AccountOfAsync(students[0].Id);

        var own = await GetAsync<RecordBookDto>(account, $"reports/students/{students[0].Id}/recordBook");
        var card = await GetAsync<GradeCardDto>(account, $"reports/students/{students[0].Id}/gradeCard");
        var foreign = await account.GetAsync($"/api/v1/reports/students/{students[1].Id}/recordBook");
        var foreignFile = await account.GetAsync(
            $"/api/v1/reports/students/{students[1].Id}/gradeCard/export?format=Pdf");
        var group = await account.GetAsync($"/api/v1/reports/groupGrades?{query}");
        var catalog = await GetAsync<List<ReportInfoDto>>(account, "reports");

        Assert.Equal(5, card.Totals.Average);
        Assert.Single(own.Semesters);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFile.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, group.StatusCode);
        Assert.All(catalog, r => Assert.True(r.ForStudent));
        Assert.Equal(2, catalog.Count);
    }

    [Fact]
    public async Task A_teacher_sees_their_subjects_and_a_dean_their_faculty()
    {
        var (course, students, query) = await GradedAsync();
        var stranger = await TeacherAsync(await TeacherIdAsync(course.Group));
        var dean = await SignInAsync("DeanOffice", await FacultyOfAsync(course.Group));
        var foreignDean = await SignInAsync(
            "DeanOffice", await FacultyOfAsync(await TestStructure.CreateGroupAsync(Database)));
        var book = $"/api/v1/reports/students/{students[0].Id}/recordBook";

        var byTeacher = await GetAsync<GroupGradesDto>(course.Teacher, $"reports/groupGrades?{query}");
        var groups = await GetAsync<GroupResultsDto>(course.Teacher, $"reports/groupResults?{query}");
        var none = await GetAsync<GroupResultsDto>(foreignDean, $"reports/groupResults?{query}");

        Assert.Equal(2, byTeacher.Subjects.Count);
        Assert.Equal(course.Group.Id, Assert.Single(groups.Groups).GroupId);
        Assert.Empty(none.Groups);
        Assert.Equal(HttpStatusCode.NotFound,
            (await stranger.GetAsync($"/api/v1/reports/groupGrades?{query}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await foreignDean.GetAsync($"/api/v1/reports/groupGrades?{query}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await dean.GetAsync(book)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await foreignDean.GetAsync(book)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await course.Teacher.GetAsync(book)).StatusCode);
    }

    /// <summary>An excellent mark, a pass at the second attempt and an absence.</summary>
    private async Task<(Course Course, IReadOnlyList<StudentDto> Students, string Query)> GradedAsync()
    {
        var course = await CourseAsync(coursework: true);
        var students = new[]
        {
            await StudentAsync(course.Group.Id),
            await StudentAsync(course.Group.Id),
            await StudentAsync(course.Group.Id)
        };
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(students[0], 5), Mark(students[1], 2), Absent(students[2]));
        var retake = await RetakeAsync(course.Teacher, exam.Id, Day);
        await GradeAsync(course.Teacher, retake.Id, Mark(students[1], 3));

        await using var context = Database.CreateContext();
        var semesterId = await context.TeachingAssignments
            .Where(a => a.Id == course.Assignment.Id)
            .Select(a => a.SemesterId)
            .SingleAsync();
        return (course, students, $"groupId={course.Group.Id}&semesterId={semesterId}");
    }
}

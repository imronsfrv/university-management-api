using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;
using UniversityManagement.Api.Tests.Schedule;

namespace UniversityManagement.Api.Tests.Grading;

/// <summary>What the grading tests share: a subject with an exam and the requests of its teacher.</summary>
public abstract class GradingApiTest(TestDatabase database) : ClassApiTest(database)
{
    protected record Course(
        HttpClient Office,
        Group Group,
        CurriculumItemDto Item,
        TeachingAssignmentDto Assignment,
        HttpClient Teacher);

    /// <summary>A subject of the first semester of 2026/2027 with a lecturer.</summary>
    protected async Task<Course> CourseAsync(string form = "Экзамен", bool coursework = false)
    {
        var office = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(office, group);
        var request = await ItemRequestAsync(office, plan.Id, Hours(lecture: 30, lab: 16, selfStudy: 44));
        var item = await PostAsync<CurriculumItemDto>(office, "curriculumItems",
            request with { ControlFormId = await FormAsync(form), HasCoursework = coursework });
        var lecture = await LectureAsync(office, group, item);
        return new Course(office, group, item, lecture, await TeacherAsync(lecture.TeacherId));
    }

    protected async Task<int> FormAsync(string name)
    {
        await using var context = Database.CreateContext();
        return await context.ControlForms.Where(f => f.Name == name).Select(f => f.Id).SingleAsync();
    }

    protected static Task<AssessmentDto> ExamAsync(Course course, DateOnly? date = null) =>
        PostAsync<AssessmentDto>(course.Teacher, "assessments", ExamRequest(course, date));

    protected static AssessmentRequest ExamRequest(Course course, DateOnly? date = null) =>
        new(course.Assignment.Id, AssessmentKind.Final, date ?? Day);

    /// <summary>A mark for everyday work, or a module.</summary>
    protected async Task<AssessmentRequest> CheckRequestAsync(
        int assignmentId, AssessmentKind kind = AssessmentKind.Current, DateOnly? date = null) =>
        new(assignmentId, kind, date ?? Day, "Контрольная 1", await FormAsync("Контрольная работа"));

    protected async Task<AssessmentDto> CheckAsync(
        Course course, AssessmentKind kind = AssessmentKind.Current, DateOnly? date = null) =>
        await PostAsync<AssessmentDto>(
            course.Teacher, "assessments", await CheckRequestAsync(course.Assignment.Id, kind, date));

    protected static GradeMarkRequest Mark(StudentDto student, byte score) => new(student.Id, score);

    protected static GradeMarkRequest Absent(StudentDto student) => new(student.Id, IsAbsent: true);

    protected static Task<HttpResponseMessage> TryGradeAsync(
        HttpClient client, int assessmentId, params GradeMarkRequest[] marks) =>
        client.PutAsJsonAsync($"/api/v1/assessments/{assessmentId}/grades", new GradeSheetRequest(marks), Json);

    protected static async Task<GradeSheetDto> GradeAsync(
        HttpClient client, int assessmentId, params GradeMarkRequest[] marks) =>
        await ResponseAssert.OkAsync<GradeSheetDto>(await TryGradeAsync(client, assessmentId, marks), Json);

    protected static Task<GradeSheetDto> SheetAsync(HttpClient client, int assessmentId) =>
        GetAsync<GradeSheetDto>(client, $"assessments/{assessmentId}/grades");

    protected static Task<HttpResponseMessage> TryCloseAsync(HttpClient client, int assessmentId) =>
        client.PostAsync($"/api/v1/assessments/{assessmentId}/close", null);

    protected static Task<HttpResponseMessage> TryReopenAsync(HttpClient client, int assessmentId) =>
        client.PostAsync($"/api/v1/assessments/{assessmentId}/reopen", null);

    protected static Task<HttpResponseMessage> TryRetakeAsync(HttpClient client, int assessmentId, DateOnly date) =>
        client.PostAsJsonAsync($"/api/v1/assessments/{assessmentId}/retakes", new RetakeRequest(date), Json);

    /// <summary>Grades the statement and closes it.</summary>
    protected static async Task<AssessmentDto> CloseAsync(
        HttpClient client, int assessmentId, params GradeMarkRequest[] marks)
    {
        await GradeAsync(client, assessmentId, marks);
        return await ResponseAssert.OkAsync<AssessmentDto>(await TryCloseAsync(client, assessmentId), Json);
    }

    protected static Task<AssessmentDto> RetakeAsync(HttpClient client, int assessmentId, DateOnly date) =>
        PostAsync<AssessmentDto>(client, $"assessments/{assessmentId}/retakes", new RetakeRequest(date));

    protected async Task TransferAsync(int studentId, int groupId, DateOnly date)
    {
        var admin = await SignInAsync("Admin");
        await PostAsync<StudentMovementDto>(admin, "studentMovements", new StudentMovementRequest
        {
            StudentId = studentId,
            Type = StudentMovementType.Transferred,
            OrderNumber = "21-ст",
            GroupId = groupId,
            Date = date
        });
    }

    protected static Task<IReadOnlyList<GradeStatisticsDto>> StatisticsAsync(
        HttpClient client, string by, string query) =>
        ListAsync<GradeStatisticsDto>(client, $"gradeStatistics/{by}?{query}");

    protected static GradeSheetRowDto Row(GradeSheetDto sheet, StudentDto student) =>
        sheet.Students.Single(s => s.StudentId == student.Id);
}

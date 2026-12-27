using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Curricula;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Schedule;

/// <summary>What the schedule tests share: a subject of the first semester, classrooms and requests.</summary>
public abstract class ScheduleApiTest(TestDatabase database) : CurriculumApiTest(database)
{
    /// <summary>A Monday of the first semester of 2026/2027, already in the past.</summary>
    protected static readonly DateOnly Day = new(2026, 9, 14);

    protected async Task<(HttpClient Office, Group Group, CurriculumItemDto Item)> SubjectAsync(
        byte semester = 1)
    {
        var office = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(office, group);
        var item = await ItemAsync(office, plan.Id, Hours(lecture: 30, lab: 16), semester);
        return (office, group, item);
    }

    protected async Task<int> ClassroomAsync()
    {
        await using var context = Database.CreateContext();
        var classroom = new Classroom
        {
            Number = 101,
            Building = new Building { Name = Unique() },
            ClassroomType = new ClassroomType { Name = Unique() }
        };
        context.Add(classroom);
        await context.SaveChangesAsync();
        return classroom.Id;
    }

    /// <summary>The account of a new student of the group.</summary>
    protected async Task<HttpClient> StudentOfAsync(int groupId)
    {
        var admin = await SignInAsync("Admin");
        var student = await PostAsync<StudentDto>(admin, "students", new RegisterStudentRequest
        {
            LastName = Unique(),
            FirstName = "Фаррух",
            BirthDate = new DateOnly(2007, 3, 15),
            Gender = Gender.Male,
            Phone = "+992 900 00 00 00",
            Address = "Душанбе, проспект Рудаки, 1",
            GroupId = groupId,
            OrderNumber = "15-ст",
            Date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-100)
        });

        var user = await TestUsers.CreateAsync(Database, "Student");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).StudentId = student.Id;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    /// <summary>A lecture assigned to a new teacher.</summary>
    protected async Task<TeachingAssignmentDto> LectureAsync(
        HttpClient office, Group group, CurriculumItemDto item, byte? stream = null, int? teacherId = null) =>
        await AssignAsync(office, item.Id, group.Id, teacherId ?? await TeacherIdAsync(group), stream: stream);

    protected async Task<TeachingAssignmentDto> LabAsync(
        HttpClient office, Group group, CurriculumItemDto item, byte subgroup) =>
        await AssignAsync(
            office, item.Id, group.Id, await TeacherIdAsync(group), LoadType.Lab, subgroup: subgroup);

    protected static Task<ScheduleEntryDto> ScheduleAsync(
        HttpClient client, int assignmentId, int classroomId, DateOnly? date = null, byte pair = 1) =>
        PostAsync<ScheduleEntryDto>(client, "scheduleEntries",
            new ScheduleEntryRequest(assignmentId, date ?? Day, pair, classroomId));

    protected static Task<HttpResponseMessage> TryScheduleAsync(
        HttpClient client, int assignmentId, int classroomId, DateOnly? date = null, byte pair = 1,
        int? teacherId = null) =>
        client.PostAsJsonAsync("/api/v1/scheduleEntries",
            new ScheduleEntryRequest(assignmentId, date ?? Day, pair, classroomId, teacherId), Json);

    protected static Task<HttpResponseMessage> MoveAsync(
        HttpClient client, ScheduleEntryDto entry, ScheduleEntryRequest request) =>
        client.PutAsJsonAsync($"/api/v1/scheduleEntries/{entry.Id}", request, Json);

    protected static Task<IReadOnlyList<ScheduleEntryDto>> OfTeacherAsync(HttpClient client, int teacherId) =>
        ListAsync<ScheduleEntryDto>(client, $"scheduleEntries?teacherId={teacherId}&pageSize=100");
}

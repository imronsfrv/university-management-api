using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Curricula;

/// <summary>What the curriculum tests share. The groups they use were admitted in 2026.</summary>
public abstract class CurriculumApiTest(TestDatabase database) : ApiTest(database)
{
    protected async Task<Group> GroupAsync()
    {
        await TestCurricula.EnsureYearAsync(Database, 2026);
        await TestCurricula.EnsureYearAsync(Database, 2027);
        return await TestStructure.CreateGroupAsync(Database);
    }

    /// <summary>One more group of the same intake.</summary>
    protected async Task<Group> SiblingAsync(Group group)
    {
        await using var context = Database.CreateContext();
        var sibling = new Group
        {
            Name = Unique(),
            Course = 1,
            AdmissionYear = group.AdmissionYear,
            StudyForm = group.StudyForm,
            EducationTypeId = group.EducationTypeId,
            SpecialtyId = group.SpecialtyId
        };
        context.Add(sibling);
        await context.SaveChangesAsync();
        return sibling;
    }

    protected static CurriculumRequest PlanRequest(Group group, StudyForm form = StudyForm.FullTime) =>
        new("План " + Unique(), group.SpecialtyId, group.AdmissionYear!.Value, form);

    protected static Task<CurriculumDto> PlanAsync(HttpClient client, Group group) =>
        PostAsync<CurriculumDto>(client, "curricula", PlanRequest(group));

    protected static CurriculumHours Hours(
        short lecture = 0, short practice = 0, short lab = 0, short selfStudy = 0) =>
        new(lecture, practice, 0, lab, 0, 0, 0, 0, 0, selfStudy);

    protected static async Task<CurriculumItemRequest> ItemRequestAsync(
        HttpClient client, int curriculumId, CurriculumHours hours, byte semester = 1)
    {
        var subjectId = await CreateNamedAsync(client, "subjects");
        var forms = await ListAsync<NamedItemDto>(client, "controlForms?pageSize=100");
        return new CurriculumItemRequest(
            curriculumId, subjectId, semester, forms.First(f => f.Name == "Экзамен").Id, false, hours);
    }

    protected static async Task<CurriculumItemDto> ItemAsync(
        HttpClient client, int curriculumId, CurriculumHours hours, byte semester = 1) =>
        await PostAsync<CurriculumItemDto>(
            client, "curriculumItems", await ItemRequestAsync(client, curriculumId, hours, semester));

    protected async Task<int> TeacherIdAsync(Group group)
    {
        await using var context = Database.CreateContext();
        var departmentId = await context.Specialties
            .Where(s => s.Id == group.SpecialtyId)
            .Select(s => s.DepartmentId)
            .SingleAsync();
        var teacher = await TestTeachers.NewAsync(context, departmentId);
        context.Add(teacher);
        await context.SaveChangesAsync();
        return teacher.Id;
    }

    /// <summary>The account of the teacher.</summary>
    protected async Task<HttpClient> TeacherAsync(int teacherId)
    {
        var user = await TestUsers.CreateAsync(Database, "Teacher");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).TeacherId = teacherId;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    protected static Task<TeachingAssignmentDto> AssignAsync(
        HttpClient client, int itemId, int groupId, int teacherId, LoadType type = LoadType.Lecture,
        byte? subgroup = null, byte? stream = null) =>
        PostAsync<TeachingAssignmentDto>(client, "teachingAssignments",
            new TeachingAssignmentRequest(itemId, groupId, teacherId, type, subgroup, stream));
}

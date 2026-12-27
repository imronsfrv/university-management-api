using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Structure;

[Collection(nameof(DatabaseCollection))]
public class StructureTests(TestDatabase database) : ApiTest(database)
{
    [Fact]
    public async Task The_structure_is_built_from_the_faculty_down_and_shown_with_names()
    {
        var client = await SignInAsync("AcademicOffice");
        var admin = await SignInAsync("Admin");
        var faculty = await CreateNamedAsync(client, "faculties");
        var department = await PostAsync<DepartmentDto>(client, "departments", new DepartmentRequest(Unique(), faculty));
        var specialty = await PostAsync<SpecialtyDto>(
            client, "specialties", new SpecialtyRequest(Unique(), "Программная инженерия", department.Id));
        var education = await CreateNamedAsync(client, "educationTypes");
        var request = new GroupRequest(Unique(), specialty.Id, education, StudyForm.Extramural, 2, 2025);

        var group = await PostAsync<GroupDto>(admin, "groups", request);

        Assert.Equal((faculty, department.Id, specialty.Code), (group.FacultyId, group.DepartmentId, group.SpecialtyCode));
        Assert.Equal((StudyForm.Extramural, (byte)2), (group.StudyForm, group.Course));
        Assert.Equal(RecordActionsDto.Full, group.Actions);
        Assert.Equal(group.Id, Assert.Single(await ListAsync<GroupDto>(
            client, $"groups?facultyId={faculty}&studyForm=Extramural&course=2")).Id);
        Assert.Empty(await ListAsync<GroupDto>(client, $"groups?facultyId={faculty}&studyForm=FullTime"));
        Assert.Equal(specialty.Id, Assert.Single(
            await ListAsync<SpecialtyDto>(client, $"specialties?facultyId={faculty}&search={specialty.Code}")).Id);
        // The academic office may look at the groups, but not change them.
        Assert.Equal(RecordActionsDto.None, (await GetAsync<GroupDto>(client, $"groups/{group.Id}")).Actions);

        await ResponseAssert.ProblemAsync(
            await client.DeleteAsync($"/api/v1/specialties/{specialty.Id}"), HttpStatusCode.Conflict, "record_in_use");
        await ResponseAssert.ProblemAsync(
            await client.PostAsJsonAsync("/api/v1/departments", new DepartmentRequest(Unique(), int.MaxValue)),
            HttpStatusCode.BadRequest, "related_not_found");
        await ResponseAssert.ProblemAsync(
            await client.PostAsJsonAsync("/api/v1/specialties", new SpecialtyRequest(specialty.Code, "Другая", department.Id)),
            HttpStatusCode.Conflict, "already_exists");
        await ResponseAssert.ProblemAsync(
            await admin.PostAsJsonAsync("/api/v1/groups", request with { Name = Unique(), Course = 7 }, Json),
            HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_classroom_number_is_unique_within_a_building()
    {
        var client = await SignInAsync("AcademicOffice");
        var building = await PostAsync<BuildingDto>(client, "buildings", new BuildingRequest(Unique(), "  "));
        var type = await CreateNamedAsync(client, "classroomTypes");
        var request = new ClassroomRequest(101, building.Id, type, Floor: 1, Capacity: 30, Equipment: "Проектор");

        var classroom = await PostAsync<ClassroomDto>(client, "classrooms", request);
        var again = await client.PostAsJsonAsync("/api/v1/classrooms", request);

        Assert.Null(building.Address);
        Assert.Equal(building.Name, classroom.BuildingName);
        await ResponseAssert.ProblemAsync(again, HttpStatusCode.Conflict, "already_exists");
        Assert.Single(await ListAsync<ClassroomDto>(client, $"classrooms?buildingId={building.Id}&minCapacity=30&search=101"));
        Assert.Empty(await ListAsync<ClassroomDto>(client, $"classrooms?buildingId={building.Id}&minCapacity=31"));
    }

    [Fact]
    public async Task A_dean_works_only_with_the_groups_of_their_faculty()
    {
        var own = await TestStructure.CreateGroupAsync(Database);
        var other = await TestStructure.CreateGroupAsync(Database);
        var faculty = own.Specialty.Department.FacultyId;
        var client = await SignInAsync("DeanOffice", faculty);
        var request = new GroupRequest(Unique(), own.SpecialtyId, own.EducationTypeId, StudyForm.FullTime, 1, 2026);

        var listed = await ListAsync<GroupDto>(client, "groups?pageSize=100");
        var created = await PostAsync<GroupDto>(client, "groups", request);

        Assert.Equal(own.Id, Assert.Single(listed).Id);
        Assert.Equal(RecordActionsDto.Full, listed[0].Actions);
        Assert.Equal(faculty, created.FacultyId);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/v1/groups/{other.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"/api/v1/groups/{other.Id}")).StatusCode);
        var foreign = request with { Name = Unique(), SpecialtyId = other.SpecialtyId };
        await ResponseAssert.ProblemAsync(
            await client.PostAsJsonAsync("/api/v1/groups", foreign, Json), HttpStatusCode.Forbidden, "forbidden");
        await ResponseAssert.ProblemAsync(
            await client.PutAsJsonAsync($"/api/v1/groups/{own.Id}", foreign, Json), HttpStatusCode.Forbidden, "forbidden");
        Assert.Equal(own.SpecialtyId, (await GetAsync<GroupDto>(client, $"groups/{own.Id}")).SpecialtyId);
    }

    [Fact]
    public async Task A_student_reads_the_structure_but_neither_changes_it_nor_sees_groups()
    {
        var client = await SignInAsync("Student");

        var faculties = await client.GetAsync("/api/v1/faculties");
        var write = await client.PostAsJsonAsync("/api/v1/faculties", new NamedItemRequest(Unique()));
        var groups = await client.GetAsync("/api/v1/groups");

        Assert.Equal(HttpStatusCode.OK, faculties.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, groups.StatusCode);
    }
}

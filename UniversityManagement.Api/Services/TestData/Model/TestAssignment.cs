using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.TestData.Model;

/// <param name="Course">The place of the subject in its semester, from 0; see <see cref="TestCourses"/>.</param>
public record TestAssignment(
    int Id,
    TestGroup Group,
    int PlanSemester,
    int Course,
    LoadType LoadType,
    byte? Subgroup,
    byte? Stream,
    int TeacherId);

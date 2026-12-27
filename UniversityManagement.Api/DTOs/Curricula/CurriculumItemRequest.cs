namespace UniversityManagement.Api.DTOs.Curricula;

public record CurriculumItemRequest(
    int CurriculumId,
    int SubjectId,
    byte Semester,
    int ControlFormId,
    bool HasCoursework,
    CurriculumHours Hours);

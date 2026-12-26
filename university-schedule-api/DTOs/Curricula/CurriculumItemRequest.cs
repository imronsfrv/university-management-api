namespace university_schedule_api.DTOs.Curricula;

public record CurriculumItemRequest(
    int CurriculumId,
    int SubjectId,
    byte Semester,
    int ControlFormId,
    bool HasCoursework,
    CurriculumHours Hours);

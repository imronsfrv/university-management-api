using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

/// <summary>The calendar semester is not sent: it follows from the group and the curriculum item.</summary>
public record TeachingAssignmentRequest(
    int CurriculumItemId,
    int GroupId,
    int TeacherId,
    LoadType LoadType,
    byte? Subgroup = null,
    byte? Stream = null);

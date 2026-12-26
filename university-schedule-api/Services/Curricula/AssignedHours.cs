using university_schedule_api.Enums;

namespace university_schedule_api.Services.Curricula;

/// <summary>What one assignment adds to the load of a teacher.</summary>
public record AssignedHours(
    int TeacherId, int SemesterId, int SubjectId, LoadType LoadType, byte? Stream, short Hours);

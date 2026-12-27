using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>What one assignment adds to the load of a teacher.</summary>
public record AssignedHours(
    int TeacherId, int SemesterId, int SubjectId, LoadType LoadType, byte? Stream, short Hours);

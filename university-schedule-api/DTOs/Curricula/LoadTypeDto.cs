using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

/// <summary><c>Key</c> is the <c>loadType</c> of a teaching assignment.</summary>
public record LoadTypeDto(string Name, LoadType Key);

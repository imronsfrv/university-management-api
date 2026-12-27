using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary><c>Key</c> is the <c>loadType</c> of a teaching assignment.</summary>
public record LoadTypeDto(string Name, LoadType Key);

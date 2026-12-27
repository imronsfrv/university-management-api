using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public record BuildingDto(int Id, string Name, string? Address) : ResourceDto(Id);

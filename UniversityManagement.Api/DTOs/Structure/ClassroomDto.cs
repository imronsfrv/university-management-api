using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public record ClassroomDto(
    int Id,
    int Number,
    string? Name,
    int BuildingId,
    string BuildingName,
    int ClassroomTypeId,
    string ClassroomTypeName,
    short? Floor,
    short? Capacity,
    string? Equipment) : ResourceDto(Id);

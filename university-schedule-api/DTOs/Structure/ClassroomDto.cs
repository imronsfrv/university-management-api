using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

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

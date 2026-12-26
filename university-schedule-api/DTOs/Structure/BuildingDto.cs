using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

public record BuildingDto(int Id, string Name, string? Address) : ResourceDto(Id);

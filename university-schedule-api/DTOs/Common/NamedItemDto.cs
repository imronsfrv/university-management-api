namespace university_schedule_api.DTOs.Common;

public record NamedItemDto(int Id, string Name) : ResourceDto(Id);

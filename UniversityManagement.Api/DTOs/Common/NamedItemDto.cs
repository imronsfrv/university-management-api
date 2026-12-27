namespace UniversityManagement.Api.DTOs.Common;

public record NamedItemDto(int Id, string Name) : ResourceDto(Id);

namespace UniversityManagement.Api.DTOs.Structure;

public record ClassroomRequest(
    int Number,
    int BuildingId,
    int ClassroomTypeId,
    string? Name = null,
    short? Floor = null,
    short? Capacity = null,
    string? Equipment = null);

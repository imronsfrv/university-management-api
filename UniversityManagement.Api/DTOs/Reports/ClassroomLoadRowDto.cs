namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="UsedPairs">Groups that are in the classroom together count once.</param>
public record ClassroomLoadRowDto(
    int ClassroomId,
    int Number,
    string? Name,
    string BuildingName,
    string TypeName,
    short? Capacity,
    int UsedPairs,
    double? Percent);

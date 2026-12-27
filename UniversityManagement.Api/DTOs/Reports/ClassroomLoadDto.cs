namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>How much of the time classrooms are used, by the schedule.</summary>
/// <param name="AvailablePairs">For how many pairs one classroom could be used in the period.</param>
public record ClassroomLoadDto(
    DateOnly DateFrom,
    DateOnly DateTo,
    int AvailablePairs,
    IReadOnlyList<ClassroomLoadRowDto> Classrooms,
    int UsedPairs,
    double? Percent);

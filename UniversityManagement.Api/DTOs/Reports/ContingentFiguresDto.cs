namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Groups">Those with at least one student.</param>
/// <param name="Students">Those studying and those on academic leave.</param>
public record ContingentFiguresDto(
    int Groups,
    int Students,
    int Studying,
    int OnLeave,
    int Male,
    int Female,
    int FullTime,
    int Mixed,
    int Extramural);

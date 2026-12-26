namespace university_schedule_api.DTOs.Reports;

public record ContingentFacultyDto(
    int FacultyId,
    string FacultyName,
    IReadOnlyList<ContingentCourseDto> Courses,
    ContingentFiguresDto Totals);

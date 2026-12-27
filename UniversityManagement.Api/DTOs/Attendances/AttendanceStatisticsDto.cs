namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>The marks of one student, group or subject.</summary>
public record AttendanceStatisticsDto(int Id, string Name, int Present, int Late, int Absent, int Excused)
    : AttendanceTotalsDto(Present, Late, Absent, Excused);

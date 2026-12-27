namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>Only marked pairs count; a late student was there.</summary>
public record AttendanceTotalsDto(int Present, int Late, int Absent, int Excused)
{
    public int Total => Present + Late + Absent + Excused;

    /// <summary>The share of pairs attended, from 0 to 100.</summary>
    public double Percent => Total == 0
        ? 0
        : Math.Round((Present + Late) * 100.0 / Total, 1, MidpointRounding.AwayFromZero);
}

namespace UniversityManagement.Api.DTOs.Reports;

public class TeachingLoadReportQuery
{
    /// <summary>Required: hours of different years are not added up.</summary>
    public int? AcademicYearId { get; set; }

    /// <summary>1 or 2; without it the whole year.</summary>
    public byte? SemesterNumber { get; set; }

    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
    public int? TeacherId { get; set; }
}

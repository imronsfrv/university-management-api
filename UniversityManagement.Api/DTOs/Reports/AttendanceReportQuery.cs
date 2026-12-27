namespace UniversityManagement.Api.DTOs.Reports;

public class AttendanceReportQuery : ReportPeriodQuery
{
    /// <summary>Required for the report by student.</summary>
    public int? GroupId { get; set; }

    public int? FacultyId { get; set; }
    public int? SubjectId { get; set; }
}

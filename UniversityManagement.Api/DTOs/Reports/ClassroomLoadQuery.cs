namespace UniversityManagement.Api.DTOs.Reports;

public class ClassroomLoadQuery : ReportPeriodQuery
{
    public int? BuildingId { get; set; }
    public int? ClassroomTypeId { get; set; }
}

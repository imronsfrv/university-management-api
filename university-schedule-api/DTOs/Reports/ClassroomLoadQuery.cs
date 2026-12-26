namespace university_schedule_api.DTOs.Reports;

public class ClassroomLoadQuery : ReportPeriodQuery
{
    public int? BuildingId { get; set; }
    public int? ClassroomTypeId { get; set; }
}

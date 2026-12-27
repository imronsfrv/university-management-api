namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>Both are required.</summary>
public class GroupGradesQuery
{
    public int? GroupId { get; set; }
    public int? SemesterId { get; set; }
}

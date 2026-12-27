namespace UniversityManagement.Api.DTOs.Reports;

public class GroupResultsQuery
{
    /// <summary>Required.</summary>
    public int? SemesterId { get; set; }

    public int? FacultyId { get; set; }

    /// <summary>The course in that semester.</summary>
    public int? Course { get; set; }
}

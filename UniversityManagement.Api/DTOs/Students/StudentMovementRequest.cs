using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>A new order. The group is named only for a transfer and a reinstatement.</summary>
public class StudentMovementRequest : IStudentOrder
{
    public int StudentId { get; set; }
    public StudentMovementType? Type { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateOnly? Date { get; set; }
    public string? Reason { get; set; }
    public int? GroupId { get; set; }
}

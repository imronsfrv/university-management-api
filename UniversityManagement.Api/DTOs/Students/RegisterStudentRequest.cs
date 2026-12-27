namespace UniversityManagement.Api.DTOs.Students;

/// <summary>A new student is always enrolled in a group by an order.</summary>
public class RegisterStudentRequest : StudentRequest, IStudentOrder
{
    public int GroupId { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateOnly? Date { get; set; }
    public string? Reason { get; set; }
}

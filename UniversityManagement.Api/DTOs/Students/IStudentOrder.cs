namespace UniversityManagement.Api.DTOs.Students;

/// <summary>What every order about a student says.</summary>
public interface IStudentOrder
{
    string OrderNumber { get; }
    DateOnly? Date { get; }
    string? Reason { get; }
}

namespace UniversityManagement.Api.DTOs.Audit;

/// <summary>One save. <c>UserId</c> is empty when nobody was logged in, such as for a wrong password.</summary>
public record AuditDto(
    int Id, int? UserId, string? IpAddress, DateTime DateCreated, IReadOnlyList<AuditLogEntryDto> LogEntries);

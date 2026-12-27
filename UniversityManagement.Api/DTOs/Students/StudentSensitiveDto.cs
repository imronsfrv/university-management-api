namespace UniversityManagement.Api.DTOs.Students;

/// <summary>Null means "not known".</summary>
public record StudentSensitiveDto(bool? IsOrphan, bool? HasDisability);

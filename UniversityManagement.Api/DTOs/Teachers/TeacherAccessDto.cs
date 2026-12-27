namespace UniversityManagement.Api.DTOs.Teachers;

/// <summary>Which parts of one teacher's record the caller may open and change.</summary>
public record TeacherAccessDto(bool CanReadFullCard, bool CanReadDocuments, bool CanEditDocuments);

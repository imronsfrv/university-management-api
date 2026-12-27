using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Teachers;

/// <summary>Without a scan the file fields are null.</summary>
public record TeacherDocumentDto(
    int Id,
    int TeacherId,
    string DocumentType,
    string? Series,
    string? Number,
    DateOnly? IssuedOn,
    string? IssuedBy,
    int? EducationTypeId,
    string? EducationTypeName,
    string? Institution,
    string? FileName,
    string? ContentType,
    int? Size) : ResourceDto(Id);

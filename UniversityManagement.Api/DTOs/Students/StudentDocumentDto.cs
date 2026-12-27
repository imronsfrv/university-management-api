using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>Without a scan the file fields are null.</summary>
public record StudentDocumentDto(
    int Id,
    int StudentId,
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

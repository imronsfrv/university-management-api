using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Teachers;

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

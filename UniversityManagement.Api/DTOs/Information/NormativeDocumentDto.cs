using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Information;

/// <summary>The file itself is downloaded from <c>/NormativeDocuments/{{id}}/file</c>. Size is in bytes.</summary>
public record NormativeDocumentDto(
    int Id,
    string Title,
    string? Description,
    string FileName,
    string ContentType,
    int Size,
    DateTime CreatedAt,
    DateTime? UpdatedAt) : ResourceDto(Id);

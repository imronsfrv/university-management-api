using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Exports;

/// <summary>Makes files of one format.</summary>
public interface IDocumentWriter
{
    ExportFormat Format { get; }
    string ContentType { get; }

    /// <summary>With the dot.</summary>
    string Extension { get; }

    byte[] Write(PrintedDocument document);
}

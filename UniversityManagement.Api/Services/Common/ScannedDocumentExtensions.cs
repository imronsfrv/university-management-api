using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Extensions;

namespace UniversityManagement.Api.Services.Common;

public static class ScannedDocumentExtensions
{
    /// <summary>Copies the form into the document; without a file the current scan stays.</summary>
    public static async Task FillAsync(
        this ScannedDocument document, DocumentForm form, CancellationToken cancellationToken)
    {
        document.DocumentType = form.DocumentType!.Trim();
        document.Series = form.Series.TrimToNull();
        document.Number = form.Number.TrimToNull();
        document.IssuedOn = form.IssuedOn;
        document.IssuedBy = form.IssuedBy.TrimToNull();
        document.EducationTypeId = form.EducationTypeId;
        document.Institution = form.Institution.TrimToNull();
        if (form.File is not { } file)
        {
            return;
        }

        var (content, contentType) = await ScanFileRules.ReadScanAsync(file, cancellationToken);

        // Only the name: some clients send a whole path.
        document.FileName = Path.GetFileName(file.FileName);
        document.ContentType = contentType;
        document.Content = content;
        document.Size = content.Length;
    }

    public static void ClearScan(this ScannedDocument document)
    {
        document.FileName = null;
        document.ContentType = null;
        document.Size = null;
        document.Content = null;
    }
}

using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Exports;

/// <summary>Turns a document into a file of the format asked for.</summary>
public class DocumentExporter(IEnumerable<IDocumentWriter> writers)
{
    // Not Path.GetInvalidFileNameChars: it depends on the server, while the file is saved by the user.
    private static readonly char[] Forbidden = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];

    public StoredFile Export(PrintedDocument document, ExportFormat format)
    {
        var writer = writers.Single(w => w.Format == format);
        var name = string.Join('-', document.Title.Split(Forbidden));
        return new StoredFile(writer.Write(document), writer.ContentType, name + writer.Extension);
    }
}

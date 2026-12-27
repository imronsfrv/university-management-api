using System.Text;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Exports;

/// <summary>
/// Only the rows of the table without its totals, for other programs. Semicolons, decimal commas and the byte order mark are what
/// Excel with Russian settings opens correctly.
/// </summary>
public class CsvDocumentWriter : IDocumentWriter
{
    private const char Separator = ';';
    private const string NewLine = "\r\n";

    public ExportFormat Format => ExportFormat.Csv;
    public string ContentType => "text/csv; charset=utf-8";
    public string Extension => ".csv";

    public byte[] Write(PrintedDocument document)
    {
        // The rows have no headings between them, so the section becomes a column.
        var divided = document.Sections.Any(s => s.Caption is not null);
        var text = new StringBuilder();
        Append(document.Columns.Select(c => c.Title), document.SectionTitle);
        foreach (var section in document.Sections)
        {
            foreach (var row in section.Rows.Where(r => !r.IsTotal))
            {
                Append(row.Cells, section.Caption);
            }
        }

        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        return [.. encoding.GetPreamble(), .. encoding.GetBytes(text.ToString())];

        void Append(IEnumerable<object?> cells, string? caption) => text
            .AppendJoin(Separator, (divided ? cells.Prepend(caption) : cells).Select(Field))
            .Append(NewLine);
    }

    private static string Field(object? value)
    {
        var text = PrintedText.Of(value);

        // Excel would run a text that looks like a formula.
        if (value is string && text.Length > 0 && "=+-@\t\r".Contains(text[0]))
        {
            text = "'" + text;
        }

        return text.AsSpan().IndexOfAny($"{Separator}\"\r\n") < 0 ? text : $"\"{text.Replace("\"", "\"\"")}\"";
    }
}

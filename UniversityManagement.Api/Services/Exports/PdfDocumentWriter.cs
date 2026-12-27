using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Options.Reports;

namespace UniversityManagement.Api.Services.Exports;

/// <summary>An A4 document to print and sign.</summary>
public class PdfDocumentWriter(IOptions<ReportOptions> options) : IDocumentWriter
{
    private const float VerticalHeaderHeight = 110;

    public ExportFormat Format => ExportFormat.Pdf;
    public string ContentType => "application/pdf";
    public string Extension => ".pdf";

    public byte[] Write(PrintedDocument document) => Document
        .Create(container => container.Page(page =>
        {
            page.Size(document.IsLandscape ? PageSizes.A4.Landscape() : PageSizes.A4);
            page.Margin(30);
            page.DefaultTextStyle(style => style.FontSize(9));
            page.Content().Column(column => Compose(column, document));
            page.Footer().AlignRight().Text(text =>
            {
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        }))
        .GeneratePdf();

    private void Compose(ColumnDescriptor column, PrintedDocument document)
    {
        column.Spacing(8);
        column.Item().AlignCenter().Text(options.Value.UniversityName).FontSize(11);
        column.Item().AlignCenter().Text(document.Title).FontSize(14).Bold();
        ComposeDetails(column, document.Details);
        column.Item().Table(table => ComposeTable(table, document));
        ComposeDetails(column, document.Totals);
        foreach (var signature in document.Signatures)
        {
            column.Item().PaddingTop(14).ShowEntire().Text($"{signature} ____________________ / ____________________ /");
        }
    }

    private static void ComposeDetails(ColumnDescriptor column, IReadOnlyList<PrintedDetail> details)
    {
        if (details.Count == 0)
        {
            return;
        }

        column.Item().Column(lines =>
        {
            foreach (var detail in details)
            {
                lines.Item().Text(text =>
                {
                    text.Span(detail.Name + ": ").SemiBold();
                    text.Span(detail.Value is null ? PrintedText.Nothing : PrintedText.Of(detail.Value));
                });
            }
        });
    }

    private static void ComposeTable(TableDescriptor table, PrintedDocument document)
    {
        table.ColumnsDefinition(columns =>
        {
            foreach (var column in document.Columns)
            {
                columns.RelativeColumn(column.Width);
            }
        });

        table.Header(header =>
        {
            foreach (var column in document.Columns)
            {
                var cell = Cell(header.Cell(), Colors.Grey.Lighten3).AlignCenter().AlignMiddle();
                (column.IsVertical ? cell.Height(VerticalHeaderHeight).RotateLeft().AlignMiddle().ScaleToFit() : cell)
                    .Text(column.Title).SemiBold();
            }
        });

        foreach (var section in document.Sections)
        {
            if (section.Caption is not null)
            {
                Cell(table.Cell().ColumnSpan((uint)document.Columns.Count)).Text(section.Caption).Bold();
            }

            foreach (var row in section.Rows)
            {
                foreach (var (value, column) in row.Cells.Zip(document.Columns))
                {
                    var cell = Cell(table.Cell());
                    var text = (column.IsVertical || PrintedText.IsNumber(value) ? cell.AlignCenter() : cell)
                        .Text(PrintedText.Of(value));
                    if (row.IsTotal)
                    {
                        text.Bold();
                    }
                }
            }
        }
    }

    private static IContainer Cell(IContainer container, string background = "#FFFFFF") =>
        container.Border(0.5f).BorderColor(Colors.Grey.Medium).Background(background)
            .PaddingVertical(2).PaddingHorizontal(3);
}

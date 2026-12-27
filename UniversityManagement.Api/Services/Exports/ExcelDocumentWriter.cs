using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Exports;

/// <summary>One sheet: the heading, the table with real numbers and dates, and the lines below it.</summary>
public class ExcelDocumentWriter : IDocumentWriter
{
    private const double MinColumnWidth = 8;
    private const double MaxColumnWidth = 50;
    private const double VerticalHeaderHeight = 130;
    private static readonly Color HeaderColor = Color.FromArgb(0xE8, 0xEC, 0xF1);

    public ExportFormat Format => ExportFormat.Xlsx;
    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public string Extension => ".xlsx";

    public byte[] Write(PrintedDocument document)
    {
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Отчёт");
        sheet.Cells[1, 1].Value = document.Title;
        sheet.Cells[1, 1].Style.Font.Size = 14;
        sheet.Cells[1, 1].Style.Font.Bold = true;

        var row = WriteDetails(sheet, 2, document.Details) + 1;
        var header = row;
        row = WriteTable(sheet, header, document);
        row = WriteDetails(sheet, row + 1, document.Totals);
        foreach (var signature in document.Signatures)
        {
            row++;
            sheet.Cells[row, 1].Value = signature + " ____________________";
            row++;
        }

        SetUpPage(sheet, header, document);
        return package.GetAsByteArray();
    }

    /// <returns>The first free row.</returns>
    private static int WriteDetails(ExcelWorksheet sheet, int row, IReadOnlyList<PrintedDetail> details)
    {
        foreach (var detail in details)
        {
            // In one cell: the first column of the table may be too narrow for a label.
            sheet.Cells[row, 1].Value = $"{detail.Name}: {(detail.Value is null ? PrintedText.Nothing : PrintedText.Of(detail.Value))}";
            row++;
        }

        return row;
    }

    /// <returns>The first free row.</returns>
    private static int WriteTable(ExcelWorksheet sheet, int header, PrintedDocument document)
    {
        var columns = document.Columns.Count;
        for (var i = 0; i < columns; i++)
        {
            sheet.Cells[header, i + 1].Value = document.Columns[i].Title;
            sheet.Cells[header, i + 1].Style.TextRotation = document.Columns[i].IsVertical ? 90 : 0;
        }

        var titles = sheet.Cells[header, 1, header, columns].Style;
        titles.Font.Bold = true;
        titles.WrapText = true;
        titles.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        titles.VerticalAlignment = ExcelVerticalAlignment.Center;
        titles.Fill.PatternType = ExcelFillStyle.Solid;
        titles.Fill.BackgroundColor.SetColor(HeaderColor);

        if (document.Columns.Any(c => c.IsVertical))
        {
            sheet.Row(header).Height = VerticalHeaderHeight;
        }

        var row = header + 1;
        foreach (var section in document.Sections)
        {
            if (section.Caption is not null)
            {
                sheet.Cells[row, 1].Value = section.Caption;
                sheet.Cells[row, 1, row, columns].Merge = true;
                sheet.Cells[row, 1].Style.Font.Bold = true;
                row++;
            }

            foreach (var line in section.Rows)
            {
                WriteRow(sheet, row, line);
                row++;
            }
        }

        var borders = sheet.Cells[header, 1, row - 1, columns].Style.Border;
        borders.Top.Style = borders.Bottom.Style = borders.Left.Style = borders.Right.Style = ExcelBorderStyle.Thin;
        return row;
    }

    private static void WriteRow(ExcelWorksheet sheet, int row, PrintedRow line)
    {
        for (var i = 0; i < line.Cells.Count; i++)
        {
            var cell = sheet.Cells[row, i + 1];
            if (line.Cells[i] is DateOnly date)
            {
                cell.Value = date.ToDateTime(TimeOnly.MinValue);
                cell.Style.Numberformat.Format = "dd.mm.yyyy";
            }
            else
            {
                // A text stays a text, even one that looks like a formula.
                cell.Value = line.Cells[i];
            }

            cell.Style.Font.Bold = line.IsTotal;
        }
    }

    private static void SetUpPage(ExcelWorksheet sheet, int header, PrintedDocument document)
    {
        // By the rows alone: the headings wrap, and the lines around the table run over the next columns.
        for (var i = 0; i < document.Columns.Count; i++)
        {
            var width = document.Sections
                .SelectMany(s => s.Rows)
                .Select(r => PrintedText.Of(r.Cells[i]).Length)
                .DefaultIfEmpty()
                .Max();
            sheet.Column(i + 1).Width = Math.Clamp(width + 3, MinColumnWidth, MaxColumnWidth);
        }

        sheet.View.FreezePanes(header + 1, 1);
        sheet.PrinterSettings.PaperSize = ePaperSize.A4;
        sheet.PrinterSettings.Orientation = document.IsLandscape ? eOrientation.Landscape : eOrientation.Portrait;
        sheet.PrinterSettings.FitToPage = true;
        sheet.PrinterSettings.FitToHeight = 0;
        sheet.PrinterSettings.RepeatRows = sheet.Cells[$"{header}:{header}"];
    }
}

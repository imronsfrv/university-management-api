using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OfficeOpenXml;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Tests.Reports;

public class DocumentExporterTests
{
    private static readonly PrintedDocument Sample = new()
    {
        Title = "Отчёт 2026/2027: \"проба\"",
        Details = [new("Группа", "ИТ-1")],
        SectionTitle = "Факультет",
        Columns = [new("Студент"), new("Балл", IsVertical: true), new("Дата")],
        Sections =
        [
            new("Первый",
            [
                PrintedRow.Of("=1+1; \"Қодирӣ\"", 4.5, new DateOnly(2026, 9, 14)),
                PrintedRow.Total("Всего", 4.5, null)
            ])
        ],
        Totals = [new("Средний балл", 4.5)],
        Signatures = ["Декан"]
    };

    [Fact]
    public void Csv_has_only_the_data_and_cannot_run_a_formula()
    {
        var file = Export(ExportFormat.Csv);

        Assert.Equal(Encoding.UTF8.GetPreamble(), file.Content[..3]);
        Assert.Equal(
            "Факультет;Студент;Балл;Дата\r\nПервый;\"'=1+1; \"\"Қодирӣ\"\"\";4,5;14.09.2026\r\n",
            Encoding.UTF8.GetString(file.Content[3..]));
    }

    [Fact]
    public void Excel_keeps_numbers_dates_and_texts_as_they_are()
    {
        using var package = new ExcelPackage(new MemoryStream(Export(ExportFormat.Xlsx).Content));
        var cells = package.Workbook.Worksheets[0].Cells;

        Assert.Equal(Sample.Title, cells[1, 1].Text);
        Assert.Equal("Студент", cells[4, 1].Text);
        Assert.Equal("Первый", cells[5, 1].Text);
        Assert.Equal(("=1+1; \"Қодирӣ\"", ""), (cells[6, 1].Value, cells[6, 1].Formula));
        Assert.Equal(4.5, cells[6, 2].Value);
        Assert.Equal(new DateTime(2026, 9, 14), cells[6, 3].GetValue<DateTime>());
    }

    [Fact]
    public void Pdf_is_a_pdf_and_the_name_of_a_file_is_safe()
    {
        var file = Export(ExportFormat.Pdf);

        Assert.Equal("%PDF", Encoding.ASCII.GetString(file.Content[..4]));
        Assert.Equal("Отчёт 2026-2027- -проба-.pdf", file.FileName);
    }

    [Fact]
    public void Pdf_has_room_for_many_subjects_with_long_names()
    {
        var name = string.Concat(Enumerable.Repeat("Основы информационной безопасности ", 6));
        var document = Sample with
        {
            Columns = [new("Студент", 5), .. Enumerable.Repeat(new PrintedColumn(name, IsVertical: true), 25)],
            Sections = [new(null, [new PrintedRow([name, .. Enumerable.Repeat<object?>("незач.", 25)])])],
            IsLandscape = true
        };

        Assert.NotEmpty(Export(ExportFormat.Pdf, document).Content);
    }

    private static StoredFile Export(ExportFormat format, PrintedDocument? document = null)
    {
        var services = new ServiceCollection().AddReports(new ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<DocumentExporter>().Export(document ?? Sample, format);
    }
}

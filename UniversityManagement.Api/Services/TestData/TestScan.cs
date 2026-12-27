using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace UniversityManagement.Api.Services.TestData;

/// <summary>A small PDF in place of a real document.</summary>
public static class TestScan
{
    public static IFormFile Create(string name)
    {
        var content = Document
            .Create(container => container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(40);
                page.Content().Column(column =>
                {
                    column.Item().Text("ОБРАЗЕЦ").FontSize(28).Bold();
                    column.Item().Text(name);
                });
            }))
            .GeneratePdf();

        return new FormFile(new MemoryStream(content), 0, content.Length, "File", $"{name}.pdf");
    }
}

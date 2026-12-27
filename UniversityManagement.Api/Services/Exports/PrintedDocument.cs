namespace UniversityManagement.Api.Services.Exports;

/// <summary>What a file shows, whatever its format: a heading, one table and the lines below it.</summary>
public record PrintedDocument
{
    /// <summary>Also the name of the file.</summary>
    public required string Title { get; init; }

    /// <summary>What the document is about, such as the group and the semester.</summary>
    public IReadOnlyList<PrintedDetail> Details { get; init; } = [];

    public required IReadOnlyList<PrintedColumn> Columns { get; init; }

    /// <summary>Parts of the table; a table that is not divided has one without a caption.</summary>
    public required IReadOnlyList<PrintedSection> Sections { get; init; }

    /// <summary>What the captions of the sections are: the title of their column in CSV.</summary>
    public string SectionTitle { get; init; } = "Раздел";

    /// <summary>The figures below the table.</summary>
    public IReadOnlyList<PrintedDetail> Totals { get; init; } = [];

    /// <summary>Who signs the printed document.</summary>
    public IReadOnlyList<string> Signatures { get; init; } = [];

    /// <summary>Turns the page on its side, for wide tables.</summary>
    public bool IsLandscape { get; init; }
}

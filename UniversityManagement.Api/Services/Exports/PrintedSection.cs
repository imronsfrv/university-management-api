namespace UniversityManagement.Api.Services.Exports;

public record PrintedSection(string? Caption, IReadOnlyList<PrintedRow> Rows);

namespace university_schedule_api.Services.Exports;

public record PrintedSection(string? Caption, IReadOnlyList<PrintedRow> Rows);

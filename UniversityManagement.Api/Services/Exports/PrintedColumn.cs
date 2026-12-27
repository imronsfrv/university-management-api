namespace UniversityManagement.Api.Services.Exports;

/// <param name="Title">The heading.</param>
/// <param name="Width">The width on a page relative to the other columns.</param>
/// <param name="IsVertical">Turns the heading on a page, so that a long one fits a narrow column.</param>
public record PrintedColumn(string Title, float Width = 1, bool IsVertical = false);

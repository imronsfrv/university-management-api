namespace UniversityManagement.Api.Services.Exports;

/// <param name="Cells">One for each column: a text, a number, a date or nothing.</param>
/// <param name="IsTotal">Stands out from the others.</param>
public record PrintedRow(IReadOnlyList<object?> Cells, bool IsTotal = false)
{
    public static PrintedRow Of(params object?[] cells) => new(cells);

    public static PrintedRow Total(params object?[] cells) => new(cells, IsTotal: true);
}

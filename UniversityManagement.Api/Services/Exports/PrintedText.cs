using System.Globalization;

namespace UniversityManagement.Api.Services.Exports;

/// <summary>How values are written in Russian documents, whatever the culture of the server.</summary>
public static class PrintedText
{
    /// <summary>Stands next to a label that has no value.</summary>
    public const string Nothing = "-";

    private static readonly NumberFormatInfo Numbers = new() { NumberDecimalSeparator = "," };

    public static string Of(object? value) => value switch
    {
        null => "",
        DateOnly date => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
        IFormattable number => number.ToString(null, Numbers),
        _ => value.ToString() ?? ""
    };

    public static bool IsNumber(object? value) => value is byte or short or int or long or decimal or double;
}

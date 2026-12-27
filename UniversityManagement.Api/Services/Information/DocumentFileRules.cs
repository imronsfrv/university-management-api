using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Information;

/// <summary>
/// Which files may be uploaded. The content type comes from the extension, never from the client, and the
/// first bytes have to agree with it, so that a renamed program or picture does not pass.
/// </summary>
public static class DocumentFileRules
{
    public const int MaxSize = 10 * 1024 * 1024;
    public const int MaxNameLength = 255;

    /// <summary>A little above <see cref="MaxSize"/>, so that the validator can explain the limit.</summary>
    public const int MaxRequestSize = MaxSize + 1024 * 1024;

    private static ReadOnlySpan<byte> OldOffice => [0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1];
    private static ReadOnlySpan<byte> Zip => "PK\u0003\u0004"u8;

    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        [".xls"] = "application/vnd.ms-excel",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        [".ppt"] = "application/vnd.ms-powerpoint",
        [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        [".odt"] = "application/vnd.oasis.opendocument.text",
        [".ods"] = "application/vnd.oasis.opendocument.spreadsheet",
        [".txt"] = "text/plain",
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg"
    };

    public static string Extensions => string.Join(", ", ContentTypes.Keys);

    public static string? ContentTypeOf(string fileName) =>
        ContentTypes.GetValueOrDefault(Path.GetExtension(fileName));

    /// <summary>Whether the content is what the extension says. Office files are told only by their container.</summary>
    public static bool Matches(string fileName, ReadOnlySpan<byte> content) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".doc" or ".xls" or ".ppt" => content.StartsWith(OldOffice),
            ".docx" or ".xlsx" or ".pptx" or ".odt" or ".ods" => content.StartsWith(Zip),
            ".txt" => IsText(content),
            _ => ContentTypeOf(fileName) is { } type && type == ScanFileRules.ScanType(content)
        };

    /// <summary>Text has no zero bytes, except in UTF-16, which begins with a mark.</summary>
    private static bool IsText(ReadOnlySpan<byte> content) =>
        !content.Contains((byte)0)
        || content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xFE])
        || content.StartsWith((ReadOnlySpan<byte>)[0xFE, 0xFF]);
}

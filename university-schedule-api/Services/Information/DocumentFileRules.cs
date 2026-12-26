namespace university_schedule_api.Services.Information;

/// <summary>
/// Which files may be uploaded. The content type comes from the extension, never from the client.
/// </summary>
public static class DocumentFileRules
{
    public const int MaxSize = 10 * 1024 * 1024;
    public const int MaxNameLength = 255;

    /// <summary>A little above <see cref="MaxSize"/>, so that the validator can explain the limit.</summary>
    public const int MaxRequestSize = MaxSize + 1024 * 1024;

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
}

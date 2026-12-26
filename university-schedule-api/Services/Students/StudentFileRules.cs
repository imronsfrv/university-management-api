using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Students;

/// <summary>
/// Which photos and scans may be uploaded. The type is told by the first bytes of the file, so that
/// a renamed file does not pass.
/// </summary>
public static class StudentFileRules
{
    public const int MaxPhotoSize = 2 * 1024 * 1024;
    public const int MaxScanSize = 10 * 1024 * 1024;
    public const int MaxNameLength = 255;

    // A little above the limits, so that the service can explain them.
    public const int MaxPhotoRequestSize = MaxPhotoSize + 1024 * 1024;
    public const int MaxScanRequestSize = MaxScanSize + 1024 * 1024;

    private const string Pdf = "application/pdf";
    private const string Jpeg = "image/jpeg";
    private const string Png = "image/png";

    private static readonly Dictionary<string, string> ScanExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = Pdf,
        [".jpg"] = Jpeg,
        [".jpeg"] = Jpeg,
        [".png"] = Png
    };

    /// <summary>The type of a photo, or null when it is neither JPG nor PNG.</summary>
    public static string? PhotoType(ReadOnlySpan<byte> content) =>
        content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? Jpeg
        : content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? Png
        : null;

    public static async Task<byte[]> ReadPhotoAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await ReadAsync(file, MaxPhotoSize, "Файл больше 2 МБ", cancellationToken);
        return PhotoType(content) is not null ? content : throw Wrong("Фото должно быть в формате JPG или PNG");
    }

    public static async Task<(byte[] Content, string ContentType)> ReadScanAsync(
        IFormFile file, CancellationToken cancellationToken)
    {
        var content = await ReadAsync(file, MaxScanSize, "Файл больше 10 МБ", cancellationToken);
        var type = content.AsSpan().StartsWith("%PDF-"u8) ? Pdf : PhotoType(content);

        return type is not null && type == ScanExtensions.GetValueOrDefault(Path.GetExtension(file.FileName))
            ? (content, type)
            : throw Wrong("Скан должен быть файлом PDF, JPG или PNG");
    }

    private static async Task<byte[]> ReadAsync(
        IFormFile? file, int maxSize, string tooLarge, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw Wrong(file is null ? "Приложите файл" : "Файл пустой");
        }

        if (file.Length > maxSize)
        {
            throw Wrong(tooLarge);
        }

        using var content = new MemoryStream();
        await file.CopyToAsync(content, cancellationToken);
        return content.ToArray();
    }

    private static Exception Wrong(string message) => FieldError.For("File", message);
}

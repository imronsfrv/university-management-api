using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Which photos may be uploaded; scans follow <see cref="ScanFileRules"/>.</summary>
public static class StudentFileRules
{
    public const int MaxPhotoSize = 2 * 1024 * 1024;

    // A little above the limit, so that the service can explain it.
    public const int MaxPhotoRequestSize = MaxPhotoSize + 1024 * 1024;

    public static async Task<byte[]> ReadPhotoAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await ScanFileRules.ReadAsync(file, MaxPhotoSize, "Файл больше 2 МБ", cancellationToken);
        return ScanFileRules.ImageType(content) is not null
            ? content
            : throw ScanFileRules.Wrong("Фото должно быть в формате JPG или PNG");
    }
}

using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Students;

public class StudentPhotoService(AppDbContext db, StudentScope scope)
{
    public async Task<StoredFile> GetAsync(int studentId, CancellationToken cancellationToken)
    {
        var photo = await scope.Granted
            .Where(s => s.Id == studentId)
            .Select(s => s.Photo)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.NotFound();

        // A photo put into the database by hand may be of another kind.
        var type = ScanFileRules.ImageType(photo) ?? "application/octet-stream";
        return new StoredFile(photo, type, $"student-{studentId}{(type == "image/png" ? ".png" : ".jpg")}");
    }

    public async Task SetAsync(int studentId, IFormFile? file, CancellationToken cancellationToken)
    {
        var student = await scope.LoadAsync(studentId, cancellationToken);
        student.Photo = await StudentFileRules.ReadPhotoAsync(file, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int studentId, CancellationToken cancellationToken)
    {
        var student = await scope.LoadAsync(studentId, cancellationToken);
        student.Photo = null;
        await db.SaveChangesAsync(cancellationToken);
    }
}

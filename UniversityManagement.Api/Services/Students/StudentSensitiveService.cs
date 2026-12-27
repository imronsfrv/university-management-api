using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Orphanhood and disability, which have permissions of their own.</summary>
public class StudentSensitiveService(AppDbContext db, StudentScope scope)
{
    public async Task<StudentSensitiveDto> GetAsync(int studentId, CancellationToken cancellationToken) =>
        await scope.Granted
            .Where(s => s.Id == studentId)
            .Select(s => new StudentSensitiveDto(s.IsOrphan, s.HasDisability))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.NotFound();

    public async Task<StudentSensitiveDto> UpdateAsync(
        int studentId, StudentSensitiveDto request, CancellationToken cancellationToken)
    {
        var student = await scope.LoadAsync(studentId, cancellationToken);
        student.IsOrphan = request.IsOrphan;
        student.HasDisability = request.HasDisability;
        await db.SaveChangesAsync(cancellationToken);
        return request;
    }
}

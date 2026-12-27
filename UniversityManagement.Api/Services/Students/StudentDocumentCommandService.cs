using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Students;

public class StudentDocumentCommandService(
    AppDbContext db, StudentScope scope, IValidator<StudentDocumentForm> validator)
{
    public async Task<int> CreateAsync(StudentDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        await scope.LoadAsync(form.StudentId, cancellationToken);

        var document = new StudentDocument { StudentId = form.StudentId };
        await document.FillAsync(form, cancellationToken);
        db.Add(document);
        await db.SaveChangesAsync(cancellationToken);
        return document.Id;
    }

    public async Task UpdateAsync(int id, StudentDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        var document = await LoadAsync(id, cancellationToken);
        if (document.StudentId != form.StudentId)
        {
            throw FieldError.For("StudentId", "Документ нельзя перенести к другому студенту");
        }

        await document.FillAsync(form, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Removes only the scan; the document stays.</summary>
    public async Task DeleteFileAsync(int id, CancellationToken cancellationToken)
    {
        (await LoadAsync(id, cancellationToken)).ClearScan();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        db.Remove(await LoadAsync(id, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<StudentDocument> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var students = scope.Granted;
        return await db.StudentDocuments
            .FirstOrDefaultAsync(d => d.Id == id && students.Any(s => s.Id == d.StudentId), cancellationToken)
            ?? throw AppException.NotFound();
    }
}

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Entities.Students;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Common;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Students;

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

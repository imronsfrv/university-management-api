using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Entities.Students;
using university_schedule_api.Exceptions;
using university_schedule_api.Extensions;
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
        await ApplyAsync(document, form, cancellationToken);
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

        await ApplyAsync(document, form, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Removes only the scan; the document stays.</summary>
    public async Task DeleteFileAsync(int id, CancellationToken cancellationToken)
    {
        var document = await LoadAsync(id, cancellationToken);
        document.FileName = null;
        document.ContentType = null;
        document.Size = null;
        document.Content = null;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        db.Remove(await LoadAsync(id, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task ApplyAsync(
        StudentDocument document, StudentDocumentForm form, CancellationToken cancellationToken)
    {
        document.DocumentType = form.DocumentType!.Trim();
        document.Series = form.Series.TrimToNull();
        document.Number = form.Number.TrimToNull();
        document.IssuedOn = form.IssuedOn;
        document.IssuedBy = form.IssuedBy.TrimToNull();
        document.EducationTypeId = form.EducationTypeId;
        document.Institution = form.Institution.TrimToNull();
        if (form.File is not { } file)
        {
            return;
        }

        var (content, contentType) = await StudentFileRules.ReadScanAsync(file, cancellationToken);

        // Only the name: some clients send a whole path.
        document.FileName = Path.GetFileName(file.FileName);
        document.ContentType = contentType;
        document.Content = content;
        document.Size = content.Length;
    }

    private async Task<StudentDocument> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var students = scope.Granted;
        return await db.StudentDocuments
            .FirstOrDefaultAsync(d => d.Id == id && students.Any(s => s.Id == d.StudentId), cancellationToken)
            ?? throw AppException.NotFound();
    }
}

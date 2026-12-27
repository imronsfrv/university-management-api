using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Teachers;

public class TeacherDocumentCommandService(
    AppDbContext db, TeacherScope scope, IValidator<TeacherDocumentForm> validator)
{
    public async Task<int> CreateAsync(TeacherDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        await scope.LoadAsync(form.TeacherId, cancellationToken);

        var document = new TeacherDocument { TeacherId = form.TeacherId };
        await document.FillAsync(form, cancellationToken);
        db.Add(document);
        await db.SaveChangesAsync(cancellationToken);
        return document.Id;
    }

    public async Task UpdateAsync(int id, TeacherDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        var document = await LoadAsync(id, cancellationToken);
        if (document.TeacherId != form.TeacherId)
        {
            throw FieldError.For("TeacherId", "Документ нельзя перенести к другому преподавателю");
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

    private async Task<TeacherDocument> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var teachers = scope.Granted;
        return await db.TeacherDocuments
            .FirstOrDefaultAsync(d => d.Id == id && teachers.Any(t => t.Id == d.TeacherId), cancellationToken)
            ?? throw AppException.NotFound();
    }
}

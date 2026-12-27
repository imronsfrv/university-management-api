using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Entities.Information;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Information;

public class NormativeDocumentCommandService(AppDbContext db, IValidator<NormativeDocumentForm> validator)
{
    public async Task<int> CreateAsync(NormativeDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        if (form.File is null)
        {
            throw FieldError.For("File", "Приложите файл");
        }

        var document = new NormativeDocument();
        await ApplyAsync(document, form, cancellationToken);
        db.Add(document);
        await db.SaveChangesAsync(cancellationToken);
        return document.Id;
    }

    public async Task UpdateAsync(int id, NormativeDocumentForm form, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(form, cancellationToken);
        var document = await LoadAsync(id, cancellationToken);
        await ApplyAsync(document, form, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        db.Remove(await LoadAsync(id, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task ApplyAsync(
        NormativeDocument document, NormativeDocumentForm form, CancellationToken cancellationToken)
    {
        document.Title = form.Title!.Trim();
        document.Description = form.Description.TrimToNull();
        if (form.File is not { } file)
        {
            return;
        }

        using var content = new MemoryStream();
        await file.CopyToAsync(content, cancellationToken);
        var bytes = content.ToArray();
        if (!DocumentFileRules.Matches(file.FileName, bytes))
        {
            throw FieldError.For("File", "Содержимое файла не соответствует его расширению");
        }

        // Only the name: some clients send a whole path.
        document.FileName = Path.GetFileName(file.FileName);
        document.ContentType = DocumentFileRules.ContentTypeOf(document.FileName)!;
        document.Content = bytes;
        document.Size = document.Content.Length;
    }

    private async Task<NormativeDocument> LoadAsync(int id, CancellationToken cancellationToken) =>
        await db.NormativeDocuments.FirstOrDefaultAsync(d => d.Id == id, cancellationToken)
        ?? throw AppException.NotFound();
}

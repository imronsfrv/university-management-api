using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Teachers;

namespace UniversityManagement.Api.Controllers.Teachers;

/// <summary>Scans come as multipart/form-data, so this is not a CrudController.</summary>
[ResourcePermissions(PermissionNames.TeachersDocumentsRead, Scoped = true)]
public class TeacherDocumentsController(TeacherDocumentService documents, TeacherDocumentCommandService commands)
    : ReadController<TeacherDocumentDto, TeacherDocumentQuery>(documents)
{
    [RequirePermission(PermissionNames.TeachersDocumentsRead, scoped: true)]
    [HttpGet("{id:int}/file")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var file = await documents.GetFileAsync(id, cancellationToken);

        // The browser must not guess another type for an uploaded file.
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content, file.ContentType, file.FileName);
    }

    [RequirePermission(PermissionNames.TeachersDocumentsManage, scoped: true)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ScanFileRules.MaxScanRequestSize)]
    public async Task<ActionResult<TeacherDocumentDto>> Create(
        [FromForm] TeacherDocumentForm form, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(form, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await documents.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.TeachersDocumentsManage, scoped: true)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ScanFileRules.MaxScanRequestSize)]
    public async Task<ActionResult<TeacherDocumentDto>> Update(
        int id, [FromForm] TeacherDocumentForm form, CancellationToken cancellationToken)
    {
        await commands.UpdateAsync(id, form, cancellationToken);
        return await documents.GetByIdAsync(id, cancellationToken);
    }

    [RequirePermission(PermissionNames.TeachersDocumentsManage, scoped: true)]
    [HttpDelete("{id:int}/file")]
    public async Task<IActionResult> DeleteFile(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteFileAsync(id, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.TeachersDocumentsManage, scoped: true)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

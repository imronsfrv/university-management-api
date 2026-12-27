using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Controllers.Students;

/// <summary>Scans come as multipart/form-data, so this is not a CrudController.</summary>
[ResourcePermissions(PermissionNames.StudentsDocumentsRead, Scoped = true)]
public class StudentDocumentsController(StudentDocumentService documents, StudentDocumentCommandService commands)
    : ReadController<StudentDocumentDto, StudentDocumentQuery>(documents)
{
    [RequirePermission(PermissionNames.StudentsDocumentsRead, scoped: true)]
    [HttpGet("{id:int}/file")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var file = await documents.GetFileAsync(id, cancellationToken);

        // The browser must not guess another type for an uploaded file.
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content, file.ContentType, file.FileName);
    }

    [RequirePermission(PermissionNames.StudentsDocumentsManage, scoped: true)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ScanFileRules.MaxScanRequestSize)]
    public async Task<ActionResult<StudentDocumentDto>> Create(
        [FromForm] StudentDocumentForm form, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(form, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await documents.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.StudentsDocumentsManage, scoped: true)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ScanFileRules.MaxScanRequestSize)]
    public async Task<ActionResult<StudentDocumentDto>> Update(
        int id, [FromForm] StudentDocumentForm form, CancellationToken cancellationToken)
    {
        await commands.UpdateAsync(id, form, cancellationToken);
        return await documents.GetByIdAsync(id, cancellationToken);
    }

    [RequirePermission(PermissionNames.StudentsDocumentsManage, scoped: true)]
    [HttpDelete("{id:int}/file")]
    public async Task<IActionResult> DeleteFile(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteFileAsync(id, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.StudentsDocumentsManage, scoped: true)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

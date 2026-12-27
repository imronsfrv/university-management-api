using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Services.Information;

namespace UniversityManagement.Api.Controllers.Information;

/// <summary>Files come as multipart/form-data, so this is not a CrudController.</summary>
[ResourcePermissions(ResourcePermissionsAttribute.AnySignedInUser)]
public class NormativeDocumentsController(
    NormativeDocumentService documents, NormativeDocumentCommandService commands)
    : ReadController<NormativeDocumentDto, PageRequest>(documents)
{
    [Authorize]
    [HttpGet("{id:int}/file")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var file = await documents.GetFileAsync(id, cancellationToken);

        // The browser must not guess another type for an uploaded file.
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content, file.ContentType, file.FileName);
    }

    [RequirePermission(PermissionNames.AnnouncementsManage)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(DocumentFileRules.MaxRequestSize)]
    public async Task<ActionResult<NormativeDocumentDto>> Create(
        [FromForm] NormativeDocumentForm form, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(form, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await documents.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.AnnouncementsManage)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(DocumentFileRules.MaxRequestSize)]
    public async Task<ActionResult<NormativeDocumentDto>> Update(
        int id, [FromForm] NormativeDocumentForm form, CancellationToken cancellationToken)
    {
        await commands.UpdateAsync(id, form, cancellationToken);
        return await documents.GetByIdAsync(id, cancellationToken);
    }

    [RequirePermission(PermissionNames.AnnouncementsManage)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

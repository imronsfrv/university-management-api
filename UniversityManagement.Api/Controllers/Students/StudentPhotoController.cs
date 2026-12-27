using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Controllers.Students;

[ApiController]
[Route("api/v1/students/{id:int}/photo")]
public class StudentPhotoController(StudentPhotoService photos) : ControllerBase
{
    [RequirePermission(PermissionNames.StudentsPhotoRead, scoped: true)]
    [HttpGet]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/jpeg", "image/png")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        var photo = await photos.GetAsync(id, cancellationToken);

        // The browser must not guess another type for an uploaded file.
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(photo.Content, photo.ContentType, photo.FileName);
    }

    [RequirePermission(PermissionNames.StudentsPhotoManage, scoped: true)]
    [HttpPut]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(StudentFileRules.MaxPhotoRequestSize)]
    public async Task<IActionResult> Set(
        int id, [FromForm] StudentPhotoForm form, CancellationToken cancellationToken)
    {
        await photos.SetAsync(id, form.File, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.StudentsPhotoManage, scoped: true)]
    [HttpDelete]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await photos.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

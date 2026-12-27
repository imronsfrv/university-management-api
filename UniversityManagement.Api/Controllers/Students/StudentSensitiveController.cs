using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Controllers.Students;

[ApiController]
[Route("api/v1/students/{id:int}/sensitive")]
public class StudentSensitiveController(StudentSensitiveService sensitive) : ControllerBase
{
    [RequirePermission(PermissionNames.StudentsSensitiveRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<StudentSensitiveDto>> Get(int id, CancellationToken cancellationToken) =>
        await sensitive.GetAsync(id, cancellationToken);

    [RequirePermission(PermissionNames.StudentsSensitiveManage, scoped: true)]
    [HttpPut]
    public async Task<ActionResult<StudentSensitiveDto>> Update(
        int id, StudentSensitiveDto request, CancellationToken cancellationToken) =>
        await sensitive.UpdateAsync(id, request, cancellationToken);
}

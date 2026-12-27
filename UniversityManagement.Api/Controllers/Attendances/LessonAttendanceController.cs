using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Services.Attendances;

namespace UniversityManagement.Api.Controllers.Attendances;

[ApiController]
[Route("api/v1/lessons/{lessonId:int}/attendance")]
public class LessonAttendanceController(AttendanceSheetService sheets) : ControllerBase
{
    [RequirePermission(PermissionNames.AttendanceRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<AttendanceSheetDto>> Get(int lessonId, CancellationToken cancellationToken) =>
        await sheets.GetAsync(lessonId, cancellationToken);

    [RequirePermission(PermissionNames.AttendanceManage, scoped: true)]
    [HttpPut]
    public async Task<ActionResult<AttendanceSheetDto>> Save(
        int lessonId, AttendanceSheetRequest request, CancellationToken cancellationToken) =>
        await sheets.SaveAsync(lessonId, request, cancellationToken);
}

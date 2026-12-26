using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Services.Students;

namespace university_schedule_api.Controllers.Students;

/// <summary>Orders are entered and corrected, never deleted, so this is not a CrudController.</summary>
[ResourcePermissions(PermissionNames.StudentsRead, Scoped = true)]
public class StudentMovementsController(StudentMovementService movements, StudentMovementCommandService commands)
    : ReadController<StudentMovementDto, StudentMovementQuery>(movements)
{
    [RequirePermission(PermissionNames.StudentsManage, scoped: true)]
    [HttpPost]
    public async Task<ActionResult<StudentMovementDto>> Create(
        StudentMovementRequest request, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await movements.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.StudentsManage, scoped: true)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentMovementDto>> Correct(
        int id, StudentMovementCorrection request, CancellationToken cancellationToken)
    {
        await commands.CorrectAsync(id, request, cancellationToken);
        return await movements.GetByIdAsync(id, cancellationToken);
    }
}

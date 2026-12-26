using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Services.Students;

namespace university_schedule_api.Controllers.Students;

/// <summary>A new student comes with an enrollment order, so this is not a CrudController.</summary>
[ResourcePermissions(PermissionNames.StudentsRead, Scoped = true)]
public class StudentsController(StudentService students, StudentCommandService commands)
    : ReadController<StudentDto, StudentQuery>(students)
{
    [RequirePermission(PermissionNames.StudentsManage, scoped: true)]
    [HttpPost]
    public async Task<ActionResult<StudentDto>> Register(
        RegisterStudentRequest request, CancellationToken cancellationToken)
    {
        var id = await commands.RegisterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await students.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.StudentsManage, scoped: true)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentDto>> Update(
        int id, StudentRequest request, CancellationToken cancellationToken)
    {
        await commands.UpdateAsync(id, request, cancellationToken);
        return await students.GetByIdAsync(id, cancellationToken);
    }

    [RequirePermission(PermissionNames.StudentsManage, scoped: true)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}

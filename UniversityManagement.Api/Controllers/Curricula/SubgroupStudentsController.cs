using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Controllers.Curricula;

/// <summary>Changed with the right to manage groups: the dean's office splits its groups.</summary>
[ApiController]
[Route("api/v1/teachingAssignments/{assignmentId:int}/students")]
public class SubgroupStudentsController(SubgroupService subgroups) : ControllerBase
{
    [RequirePermission(PermissionNames.GroupsRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<SubgroupListDto>> Get(int assignmentId, CancellationToken cancellationToken) =>
        await subgroups.GetAsync(assignmentId, cancellationToken);

    [RequirePermission(PermissionNames.GroupsManage, scoped: true)]
    [HttpPut]
    public async Task<ActionResult<SubgroupListDto>> Save(
        int assignmentId, SubgroupListRequest request, CancellationToken cancellationToken) =>
        await subgroups.SaveAsync(assignmentId, request, cancellationToken);

    /// <summary>Splits those who are in neither subgroup of these classes between the two.</summary>
    [RequirePermission(PermissionNames.GroupsManage, scoped: true)]
    [HttpPost("split")]
    public async Task<ActionResult<SubgroupListDto>> Split(int assignmentId, CancellationToken cancellationToken) =>
        await subgroups.SplitAsync(assignmentId, cancellationToken);
}

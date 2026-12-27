using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.AssignmentsRead, PermissionNames.AssignmentsManage, Scoped = true)]
public class TeachingAssignmentsController(
    ICrudService<TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest> service)
    : CrudController<TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest>(service);

using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.AssignmentsRead, PermissionNames.AssignmentsManage, Scoped = true)]
public class TeachingAssignmentsController(
    ICrudService<TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest> service)
    : CrudController<TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest>(service);

using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Access;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Access;

[ResourcePermissions(PermissionNames.UsersRead)]
public class RolesController(IReadService<RoleDto, PageRequest> service)
    : ReadController<RoleDto, PageRequest>(service);

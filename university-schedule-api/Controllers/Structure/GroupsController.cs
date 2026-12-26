using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Structure;

[ResourcePermissions(PermissionNames.GroupsRead, PermissionNames.GroupsManage, Scoped = true)]
public class GroupsController(ICrudService<GroupDto, GroupQuery, GroupRequest> service)
    : CrudController<GroupDto, GroupQuery, GroupRequest>(service);

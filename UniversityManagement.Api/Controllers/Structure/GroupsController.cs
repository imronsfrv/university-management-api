using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Structure;

[ResourcePermissions(PermissionNames.GroupsRead, PermissionNames.GroupsManage, Scoped = true)]
public class GroupsController(ICrudService<GroupDto, GroupQuery, GroupRequest> service)
    : CrudController<GroupDto, GroupQuery, GroupRequest>(service);

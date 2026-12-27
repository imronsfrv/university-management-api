using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Schedule;

[ResourcePermissions(ResourcePermissionsAttribute.AnySignedInUser, PermissionNames.ScheduleManage)]
public class BellsController(ICrudService<BellDto, PageRequest, BellRequest> service)
    : CrudController<BellDto, PageRequest, BellRequest>(service);

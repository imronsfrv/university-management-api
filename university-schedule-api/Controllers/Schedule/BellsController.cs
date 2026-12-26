using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Schedule;

[ResourcePermissions(ResourcePermissionsAttribute.AnySignedInUser, PermissionNames.ScheduleManage)]
public class BellsController(ICrudService<BellDto, PageRequest, BellRequest> service)
    : CrudController<BellDto, PageRequest, BellRequest>(service);

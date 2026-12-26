using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Schedule;

[ResourcePermissions(PermissionNames.ScheduleRead, PermissionNames.ScheduleManage, Scoped = true)]
public class ScheduleEntriesController(
    ICrudService<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest> service)
    : CrudController<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest>(service);

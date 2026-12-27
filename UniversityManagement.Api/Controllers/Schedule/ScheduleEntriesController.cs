using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Schedule;

[ResourcePermissions(PermissionNames.ScheduleRead, PermissionNames.ScheduleManage, Scoped = true)]
public class ScheduleEntriesController(
    ICrudService<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest> service)
    : CrudController<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest>(service);

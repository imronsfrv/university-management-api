using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Information;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Information;

[ResourcePermissions(ResourcePermissionsAttribute.AnySignedInUser, PermissionNames.AnnouncementsManage)]
public class AnnouncementsController(ICrudService<AnnouncementDto, PageRequest, AnnouncementRequest> service)
    : CrudController<AnnouncementDto, PageRequest, AnnouncementRequest>(service);

using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Information;

[ResourcePermissions(ResourcePermissionsAttribute.AnySignedInUser, PermissionNames.AnnouncementsManage)]
public class AnnouncementsController(ICrudService<AnnouncementDto, PageRequest, AnnouncementRequest> service)
    : CrudController<AnnouncementDto, PageRequest, AnnouncementRequest>(service);

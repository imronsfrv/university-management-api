using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Access;

[ResourcePermissions(PermissionNames.UsersRead)]
public class PermissionsController(IReadService<PermissionDto, PageRequest> service)
    : ReadController<PermissionDto, PageRequest>(service);

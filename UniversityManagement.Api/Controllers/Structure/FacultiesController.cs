using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Structure;

namespace UniversityManagement.Api.Controllers.Structure;

[ResourcePermissions(PermissionNames.StructureRead, PermissionNames.StructureManage)]
public class FacultiesController(FacultyService service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

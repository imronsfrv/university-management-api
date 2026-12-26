using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Structure;

namespace university_schedule_api.Controllers.Structure;

[ResourcePermissions(PermissionNames.StructureRead, PermissionNames.StructureManage)]
public class FacultiesController(FacultyService service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

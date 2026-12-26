using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Structure;

[ResourcePermissions(PermissionNames.StructureRead, PermissionNames.StructureManage)]
public class ClassroomsController(ICrudService<ClassroomDto, ClassroomQuery, ClassroomRequest> service)
    : CrudController<ClassroomDto, ClassroomQuery, ClassroomRequest>(service);

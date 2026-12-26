using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Teachers;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Teachers;

[ResourcePermissions(PermissionNames.TeachersRead, PermissionNames.TeachersManage, Scoped = true)]
public class TeachersController(ICrudService<TeacherDto, TeacherQuery, TeacherRequest> service)
    : CrudController<TeacherDto, TeacherQuery, TeacherRequest>(service);

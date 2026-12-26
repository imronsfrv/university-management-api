using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Students;

[ResourcePermissions(PermissionNames.StudentsRead, PermissionNames.StudentsManage, Scoped = true)]
public class StudentParentsController(
    ICrudService<StudentParentDto, StudentParentQuery, StudentParentRequest> service)
    : CrudController<StudentParentDto, StudentParentQuery, StudentParentRequest>(service);

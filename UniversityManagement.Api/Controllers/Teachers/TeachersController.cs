using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Teachers;

[ResourcePermissions(PermissionNames.TeachersRead, PermissionNames.TeachersManage, Scoped = true)]
public class TeachersController(ICrudService<TeacherDto, TeacherQuery, TeacherRequest> service)
    : CrudController<TeacherDto, TeacherQuery, TeacherRequest>(service);

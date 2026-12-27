using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Students;

[ResourcePermissions(PermissionNames.StudentsRead, PermissionNames.StudentsManage, Scoped = true)]
public class StudentParentsController(
    ICrudService<StudentParentDto, StudentParentQuery, StudentParentRequest> service)
    : CrudController<StudentParentDto, StudentParentQuery, StudentParentRequest>(service);

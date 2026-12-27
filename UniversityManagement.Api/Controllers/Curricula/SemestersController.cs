using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class SemestersController(ICrudService<SemesterDto, SemesterQuery, SemesterRequest> service)
    : CrudController<SemesterDto, SemesterQuery, SemesterRequest>(service);

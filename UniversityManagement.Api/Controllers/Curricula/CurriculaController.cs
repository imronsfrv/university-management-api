using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.CurriculaRead, PermissionNames.CurriculaManage, Scoped = true)]
public class CurriculaController(
    ICrudService<CurriculumDto, CurriculumQuery, CurriculumRequest> service)
    : CrudController<CurriculumDto, CurriculumQuery, CurriculumRequest>(service);

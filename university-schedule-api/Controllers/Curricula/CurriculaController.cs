using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.CurriculaRead, PermissionNames.CurriculaManage, Scoped = true)]
public class CurriculaController(
    ICrudService<CurriculumDto, CurriculumQuery, CurriculumRequest> service)
    : CrudController<CurriculumDto, CurriculumQuery, CurriculumRequest>(service);

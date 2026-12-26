using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class AcademicYearsController(ICrudService<AcademicYearDto, PageRequest, AcademicYearRequest> service)
    : CrudController<AcademicYearDto, PageRequest, AcademicYearRequest>(service);

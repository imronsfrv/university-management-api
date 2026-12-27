using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Curricula;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class AcademicYearsController(ICrudService<AcademicYearDto, PageRequest, AcademicYearRequest> service)
    : CrudController<AcademicYearDto, PageRequest, AcademicYearRequest>(service);

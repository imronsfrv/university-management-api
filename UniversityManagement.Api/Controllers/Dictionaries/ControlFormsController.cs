using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Dictionaries;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class ControlFormsController(ICrudService<ControlFormDto, PageRequest, ControlFormRequest> service)
    : CrudController<ControlFormDto, PageRequest, ControlFormRequest>(service);

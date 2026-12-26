using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Dictionaries;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class ControlFormsController(ICrudService<ControlFormDto, PageRequest, ControlFormRequest> service)
    : CrudController<ControlFormDto, PageRequest, ControlFormRequest>(service);

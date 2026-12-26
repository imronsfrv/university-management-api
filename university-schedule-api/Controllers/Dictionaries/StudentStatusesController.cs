using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Dictionaries;

namespace university_schedule_api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead)]
public class StudentStatusesController(StudentStatusService service)
    : ReadController<NamedItemDto, PageRequest>(service);

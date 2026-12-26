using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Services.Dictionaries;

namespace university_schedule_api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class ClassroomTypesController(DictionaryService<ClassroomType> service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

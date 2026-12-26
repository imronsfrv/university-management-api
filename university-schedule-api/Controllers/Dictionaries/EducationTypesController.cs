using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Services.Dictionaries;

namespace university_schedule_api.Controllers.Dictionaries;

/// <summary>Levels of education, such as bachelor or master.</summary>
[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class EducationTypesController(DictionaryService<EducationType> service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

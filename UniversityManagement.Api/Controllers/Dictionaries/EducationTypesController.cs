using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Controllers.Dictionaries;

/// <summary>Levels of education, such as bachelor or master.</summary>
[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class EducationTypesController(DictionaryService<EducationType> service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

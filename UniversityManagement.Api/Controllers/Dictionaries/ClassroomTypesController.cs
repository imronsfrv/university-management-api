using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class ClassroomTypesController(DictionaryService<ClassroomType> service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

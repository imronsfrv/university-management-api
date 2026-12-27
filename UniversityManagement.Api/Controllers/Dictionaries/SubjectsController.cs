using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead, PermissionNames.DictionariesManage)]
public class SubjectsController(DictionaryService<Subject> service)
    : CrudController<NamedItemDto, PageRequest, NamedItemRequest>(service);

using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Controllers.Dictionaries;

[ResourcePermissions(PermissionNames.DictionariesRead)]
public class StudentStatusesController(StudentStatusService service)
    : ReadController<NamedItemDto, PageRequest>(service);

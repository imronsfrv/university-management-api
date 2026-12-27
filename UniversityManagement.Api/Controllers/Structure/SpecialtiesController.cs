using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Structure;

[ResourcePermissions(PermissionNames.StructureRead, PermissionNames.StructureManage)]
public class SpecialtiesController(ICrudService<SpecialtyDto, SpecialtyQuery, SpecialtyRequest> service)
    : CrudController<SpecialtyDto, SpecialtyQuery, SpecialtyRequest>(service);

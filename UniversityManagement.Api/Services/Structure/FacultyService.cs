using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Structure;

public class FacultyService(AppDbContext db, ICurrentAccess current) : NamedItemService<Faculty>(db, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;
}

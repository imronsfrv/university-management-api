using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Structure;

public class FacultyService(AppDbContext db, ICurrentAccess current) : NamedItemService<Faculty>(db, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;
}

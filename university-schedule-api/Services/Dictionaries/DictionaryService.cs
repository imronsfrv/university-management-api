using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.Entities.Common;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Dictionaries;

/// <summary>Any dictionary that has nothing but a name.</summary>
public class DictionaryService<TEntity>(AppDbContext db, ICurrentAccess current)
    : NamedItemService<TEntity>(db, current)
    where TEntity : NamedEntity, new()
{
    protected override string ManagePermission => PermissionNames.DictionariesManage;
}

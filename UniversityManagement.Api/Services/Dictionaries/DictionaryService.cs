using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Dictionaries;

/// <summary>Any dictionary that has nothing but a name.</summary>
public class DictionaryService<TEntity>(AppDbContext db, ICurrentAccess current)
    : NamedItemService<TEntity>(db, current)
    where TEntity : NamedEntity, new()
{
    protected override string ManagePermission => PermissionNames.DictionariesManage;
}

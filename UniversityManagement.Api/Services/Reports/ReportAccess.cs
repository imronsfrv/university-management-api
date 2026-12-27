using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Reports;

public static class ReportAccess
{
    /// <summary>Figures of faculties and buildings have no "own" part, so a teacher does not see them.</summary>
    public static void EnsureNotOnlyOwn(this ICurrentAccess current)
    {
        if (current.Granted!.OnlyOwn)
        {
            throw AppException.Forbidden(ErrorKeys.Forbidden);
        }
    }
}

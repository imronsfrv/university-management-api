using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Access.Permissions;

namespace university_schedule_api.Services.Reports;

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

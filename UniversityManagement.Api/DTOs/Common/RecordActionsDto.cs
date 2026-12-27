namespace UniversityManagement.Api.DTOs.Common;

/// <summary>What the caller may do with one record.</summary>
public record RecordActionsDto(bool CanEdit, bool CanDelete)
{
    public static readonly RecordActionsDto None = new(false, false);
    public static readonly RecordActionsDto Full = new(true, true);
}

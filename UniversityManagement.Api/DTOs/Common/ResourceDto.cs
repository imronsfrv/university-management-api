namespace UniversityManagement.Api.DTOs.Common;

/// <summary>A record that tells the interface which buttons to show for it.</summary>
public abstract record ResourceDto(int Id) : IDto
{
    public RecordActionsDto Actions { get; init; } = RecordActionsDto.None;
}

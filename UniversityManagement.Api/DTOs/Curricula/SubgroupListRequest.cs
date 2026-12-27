namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary>Everyone of the subgroup: those left out are removed from it.</summary>
public record SubgroupListRequest(IReadOnlyList<int> StudentIds);

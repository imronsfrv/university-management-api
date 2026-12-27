namespace UniversityManagement.Api.Entities.Common;

/// <summary>A record known by its name, unique among the ones that are not deleted.</summary>
public abstract class NamedEntity : BaseEntity
{
    public string Name { get; set; } = null!;
}

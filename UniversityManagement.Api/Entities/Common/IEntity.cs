namespace UniversityManagement.Api.Entities.Common;

/// <summary>What every ordinary record has. Removing one only marks it as deleted.</summary>
public interface IEntity
{
    int Id { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    bool IsDeleted { get; set; }
}

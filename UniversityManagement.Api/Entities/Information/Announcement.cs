using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Information;

public class Announcement : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;
}

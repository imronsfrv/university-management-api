using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Information;

public class Announcement : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;
}

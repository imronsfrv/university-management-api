using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Information;

public record AnnouncementDto(int Id, string Title, string Text, DateTime CreatedAt, DateTime? UpdatedAt)
    : ResourceDto(Id);

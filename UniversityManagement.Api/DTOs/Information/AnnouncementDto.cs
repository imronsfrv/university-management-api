using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Information;

public record AnnouncementDto(int Id, string Title, string Text, DateTime CreatedAt, DateTime? UpdatedAt)
    : ResourceDto(Id);

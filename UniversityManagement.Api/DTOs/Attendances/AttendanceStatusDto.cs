using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Attendances;

public record AttendanceStatusDto(string Name, AttendanceStatus Key);

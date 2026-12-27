using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Attendances;

/// <param name="Status">Empty removes the mark.</param>
/// <param name="Reason">Required for an excused absence, not allowed for a student who was there.</param>
public record AttendanceMarkRequest(int StudentId, AttendanceStatus? Status, string? Reason = null);

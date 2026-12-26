using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Students;

public record StudentMovementDto(
    int Id,
    int StudentId,
    string StudentName,
    StudentMovementType Type,
    string OrderNumber,
    DateOnly Date,
    string? Reason,
    int GroupId,
    string GroupName,
    int? PreviousGroupId,
    string? PreviousGroupName) : ResourceDto(Id);

using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Students;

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

using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>One mark of a student, with the pair it belongs to.</summary>
public record AttendanceDto(
    int Id,
    int LessonId,
    DateOnly Date,
    byte PairNumber,
    int SubjectId,
    string SubjectName,
    LoadType LoadType,
    int GroupId,
    string GroupName,
    int StudentId,
    string StudentName,
    AttendanceStatus Status,
    string? Reason) : IDto;

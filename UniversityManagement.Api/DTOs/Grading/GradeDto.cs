using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>One result of a student: a mark, pass or fail, or an absence.</summary>
public record GradeDto(
    int Id,
    int AssessmentId,
    AssessmentKind Kind,
    string AssessmentName,
    DateOnly Date,
    byte Attempt,
    int SubjectId,
    string SubjectName,
    int SemesterId,
    int GroupId,
    string GroupName,
    int StudentId,
    string StudentName,
    byte? Score,
    bool? IsPassed,
    bool IsAbsent,
    int TeacherId,
    string TeacherName,
    DateOnly GradedOn) : IDto;

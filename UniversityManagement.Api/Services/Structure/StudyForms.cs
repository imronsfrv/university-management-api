using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Structure;

/// <summary>How the interface shows each form of study.</summary>
public static class StudyForms
{
    public static IReadOnlyList<StudyFormDto> All { get; } =
    [
        new("Очная", StudyForm.FullTime),
        new("Очно-заочная", StudyForm.Mixed),
        new("Заочная", StudyForm.Extramural)
    ];
}

using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Structure;

/// <summary><c>Key</c> is the <c>studyForm</c> of a group.</summary>
public record StudyFormDto(string Name, StudyForm Key);

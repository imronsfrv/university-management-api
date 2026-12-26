using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Structure;

/// <summary><c>Key</c> is the <c>studyForm</c> of a group.</summary>
public record StudyFormDto(string Name, StudyForm Key);

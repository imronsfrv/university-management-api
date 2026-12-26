using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Dictionaries;

/// <summary><c>IsPassFail</c>: the result is pass or fail instead of a mark from 2 to 5.</summary>
public record ControlFormDto(int Id, string Name, bool IsPassFail) : ResourceDto(Id);

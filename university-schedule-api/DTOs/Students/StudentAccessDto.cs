using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Students;

/// <summary>Which parts of one student's record the caller may open and change.</summary>
public record StudentAccessDto(
    bool CanReadFullCard,
    bool CanReadSensitive,
    bool CanEditSensitive,
    bool CanReadDocuments,
    bool CanEditDocuments,
    bool CanReadPhoto,
    bool CanEditPhoto,
    bool? HasPhoto,
    IReadOnlyList<StudentMovementType> AllowedMovements);

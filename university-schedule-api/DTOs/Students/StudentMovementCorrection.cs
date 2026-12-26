namespace university_schedule_api.DTOs.Students;

/// <summary>Fixes a typo; what the order did stays as it is.</summary>
public record StudentMovementCorrection(string OrderNumber, string? Reason);

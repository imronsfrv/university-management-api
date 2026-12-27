using System.Text.Json;

namespace UniversityManagement.Api.DTOs.Audit;

/// <summary>A changed field; the values keep their JSON type.</summary>
public record AuditValueDto(string Name, JsonElement? OldValue, JsonElement? NewValue);

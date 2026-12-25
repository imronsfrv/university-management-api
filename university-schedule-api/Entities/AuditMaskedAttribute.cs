namespace university_schedule_api.Entities;

/// <summary>The audit log records that the property changed, but never its value.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditMaskedAttribute : Attribute;

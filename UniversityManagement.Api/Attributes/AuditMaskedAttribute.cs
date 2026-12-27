namespace UniversityManagement.Api.Attributes;

/// <summary>The audit log records that the property changed, but never its value.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditMaskedAttribute : Attribute;

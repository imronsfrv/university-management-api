namespace UniversityManagement.Api.Attributes;

/// <summary>Changes of the property are not written to the audit log.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditIgnoreAttribute : Attribute;

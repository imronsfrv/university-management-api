using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace university_schedule_api.Data.Converters;

/// <summary>Every datetime2 column holds UTC, but SQL Server does not say so when it is read back.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

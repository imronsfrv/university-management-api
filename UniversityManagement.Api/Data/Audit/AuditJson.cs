using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UniversityManagement.Api.Data.Audit;

/// <summary>How the changed values are stored in the database.</summary>
internal static class AuditJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        // Keeps Russian text readable in the table.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialize(IReadOnlyCollection<AuditChange> changes) =>
        JsonSerializer.Serialize(changes, Options);
}

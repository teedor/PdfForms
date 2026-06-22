using System.Text.Json;

namespace PdfForms.Core.Sessions;

/// <summary>
/// Single source of truth for how sessions are (de)serialized. camelCase so the on-disk
/// JSON matches exactly what the browser editor produces and consumes.
/// </summary>
public static class SessionJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };
}

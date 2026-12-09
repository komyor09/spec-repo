using System.Text.Json;
using System.Text.Json.Serialization;
using Poliklinika.Core.Models;

namespace Poliklinika.Core.Services;

/// <summary>
/// Сохраняет врача вместе со специальностью, а при загрузке создаёт
/// нужный подкласс (Therapist, Surgeon, Cardiologist, Pediatrician).
/// </summary>
public sealed class DoctorJsonConverter : JsonConverter<Doctor>
{
    public override Doctor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using JsonDocument document = JsonDocument.ParseValue(ref reader);
        JsonElement root = document.RootElement;

        string kindText = root.TryGetProperty("Kind", out JsonElement kindElement)
            ? kindElement.GetString() ?? nameof(DoctorKind.Therapist)
            : nameof(DoctorKind.Therapist);

        DoctorKind kind = Enum.TryParse(kindText, ignoreCase: true, out DoctorKind parsed)
            ? parsed
            : DoctorKind.Therapist;

        Doctor doctor = DoctorFactory.Create(kind);
        doctor.Id = root.TryGetProperty("Id", out JsonElement id) ? id.GetInt32() : 0;
        doctor.FullName = root.TryGetProperty("FullName", out JsonElement name) ? name.GetString() ?? "" : "";
        doctor.Cabinet = root.TryGetProperty("Cabinet", out JsonElement cabinet) ? cabinet.GetInt32() : 0;
        return doctor;
    }

    public override void Write(Utf8JsonWriter writer, Doctor value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("Id", value.Id);
        writer.WriteString("FullName", value.FullName);
        writer.WriteNumber("Cabinet", value.Cabinet);
        writer.WriteString("Kind", value.Kind.ToString());
        writer.WriteEndObject();
    }
}

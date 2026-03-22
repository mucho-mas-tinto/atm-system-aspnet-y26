using ATM.System.Domain.Accounts;
using ATM.System.Domain.Sessions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ATM.System.Infrastructure.Persistence.Converters;

public class SessionInfoJsonConverter : JsonConverter<SessionInfo>
{
    private const string TypeProperty = "$type";

    public override SessionInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        JsonElement root = doc.RootElement;

        if (!root.TryGetProperty(TypeProperty, out JsonElement typeProp))
        {
            throw new JsonException("Missing $type property.");
        }

        string? type = typeProp.GetString();

        return type switch
        {
            nameof(SessionInfo.UserSessionInfo) => ReadUserSession(root),
            nameof(SessionInfo.AdminSessionInfo) => new SessionInfo.AdminSessionInfo(),
            _ => throw new JsonException($"Unknown session type: {type}"),
        };
    }

    public override void Write(Utf8JsonWriter writer, SessionInfo value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        switch (value)
        {
            case SessionInfo.UserSessionInfo user:
                writer.WriteString(TypeProperty, nameof(SessionInfo.UserSessionInfo));
                writer.WriteString("AccountNumber", user.AccountNumber.Value);
                break;

            case SessionInfo.AdminSessionInfo:
                writer.WriteString(TypeProperty, nameof(SessionInfo.AdminSessionInfo));
                break;
        }

        writer.WriteEndObject();
    }

    private static SessionInfo.UserSessionInfo ReadUserSession(JsonElement root)
    {
        if (!root.TryGetProperty("AccountNumber", out JsonElement accountProp))
        {
            throw new JsonException("Missing AccountNumber property.");
        }

        string? accountNumber = accountProp.ValueKind == JsonValueKind.Object
            && accountProp.TryGetProperty("Value", out JsonElement valueProp)
                ? valueProp.GetString()
                : accountProp.GetString();

        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            throw new JsonException("AccountNumber cannot be null or empty.");
        }

        return new SessionInfo.UserSessionInfo(new AccountNumber(accountNumber));
    }
}
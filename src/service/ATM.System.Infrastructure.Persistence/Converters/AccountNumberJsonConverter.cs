using ATM.System.Domain.Accounts;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ATM.System.Infrastructure.Persistence.Converters;

public class AccountNumberJsonConverter : JsonConverter<AccountNumber>
{
    public override AccountNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, AccountNumber value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}
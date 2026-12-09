using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ClientRoutingCode
{
    /// <summary>Routing code type.</summary>
    /// <seealso cref="ClientRoutingCodeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Routing code value.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}

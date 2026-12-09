using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The partial payer creation request. Any subset of fields can be supplied, starting at an empty object (<c>{}</c>).</summary>
public class PayersCreateRequest
{
    /// <summary>Nickname of the payer.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Details of the payer.</summary>
    [JsonProperty("payer")]
    public PayersCreateRequestPayer? Payer { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payto information.</summary>
public class Payto
{
    [JsonProperty("bsb")]
    public Bsb? Bsb { get; set; }

    /// <summary>The Pay ID of the recipient.</summary>
    [JsonProperty("pay_id")]
    public PayId? PayId { get; set; }
}

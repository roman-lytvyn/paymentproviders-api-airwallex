using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Cash App Pay information.</summary>
public class CashAppPay
{
    /// <summary>A unique identifier for individuals and businesses using Cash App. Only present for Payment Intents with verified consent.</summary>
    [JsonProperty("cashtag")]
    public string? Cashtag { get; set; }
}

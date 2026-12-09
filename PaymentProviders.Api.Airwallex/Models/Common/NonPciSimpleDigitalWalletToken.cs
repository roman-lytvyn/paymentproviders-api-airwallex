using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the digital wallet token used for the transaction, if applicable.</summary>
public class NonPciSimpleDigitalWalletToken
{
    /// <summary>Unique identifier for the digital token.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payment method used. One of: <c>APPLE_PAY</c>, <c>GOOGLE_PAY</c>, <c>CARD_ON_FILE</c>.</summary>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }
}

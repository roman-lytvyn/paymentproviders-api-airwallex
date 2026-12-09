using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tip information.</summary>
public class PaymentIntentsCreateRequestOrderTip
{
    /// <summary>The tip amount. This amount is included in the total <c>amount</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Surcharge Information.</summary>
public class PaymentIntentsCreateRequestOrderSurcharge
{
    /// <summary>The surcharge amount. This amount is included in the Payment Intent's total <c>amount</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }
}

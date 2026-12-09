using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Surcharge Information.</summary>
public class SurchargeRes
{
    /// <summary>The surcharge amount. This amount is included in the Payment Intent's total <c>amount</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The surcharge rate in percentage. For example, 5 represents a 5% surcharge.</summary>
    [JsonProperty("percent")]
    public decimal? Percent { get; set; }
}

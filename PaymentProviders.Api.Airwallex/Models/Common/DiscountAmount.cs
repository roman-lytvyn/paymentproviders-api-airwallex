using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DiscountAmount
{
    /// <summary>The amount of the applied discount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>ID of the Discount object which is applied.</summary>
    [JsonProperty("applied_discount_id")]
    public string? AppliedDiscountId { get; set; }
}

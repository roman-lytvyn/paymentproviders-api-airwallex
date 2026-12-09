using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Discount used by the customer.</summary>
public class PaymentIntentsUpdateRequestOrderDiscount
{
    /// <summary>Coupon code used.</summary>
    [JsonProperty("coupon_code")]
    public string? CouponCode { get; set; }
}

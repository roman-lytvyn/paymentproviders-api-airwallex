using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BillingCheckoutsCreateRequestLineItemsItemDiscountsItem
{
    /// <summary>Coupon to redeem into a discount for this resource. Only required when <c>type</c> = <c>COUPON</c>.</summary>
    [JsonProperty("coupon")]
    public BillingCheckoutsCreateRequestLineItemsItemDiscountsItemCoupon? Coupon { get; set; }

    /// <summary>Specifies how to obtain the discount. One of: <c>COUPON</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

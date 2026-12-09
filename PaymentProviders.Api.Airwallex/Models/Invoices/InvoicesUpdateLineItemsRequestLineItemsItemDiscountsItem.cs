using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesUpdateLineItemsRequestLineItemsItemDiscountsItem
{
    /// <summary>Coupon to redeem into a discount for this resource. Only required when <c>type</c> = <c>COUPON</c>.</summary>
    [JsonProperty("coupon")]
    public InvoicesUpdateLineItemsRequestLineItemsItemDiscountsItemCoupon? Coupon { get; set; }

    /// <summary>Specifies how to obtain a new discount. One of: <c>COUPON</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

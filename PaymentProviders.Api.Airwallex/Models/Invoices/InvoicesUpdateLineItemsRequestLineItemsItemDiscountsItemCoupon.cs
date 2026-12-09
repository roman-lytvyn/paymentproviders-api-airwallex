using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Coupon to redeem into a discount for this resource. Only required when <c>type</c> = <c>COUPON</c>.</summary>
public class InvoicesUpdateLineItemsRequestLineItemsItemDiscountsItemCoupon
{
    /// <summary>Id of the Coupon object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}

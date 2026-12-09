using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DiscountResponse
{
    /// <summary>The fixed amount to deduct when <c>discount_model</c> is <c>FLAT</c>.</summary>
    [JsonProperty("amount_off")]
    public decimal? AmountOff { get; set; }

    /// <summary>Specifies the type of object this discount applies to. Possible values: - <c>SUBSCRIPTION</c>: Applies to an entire subscription. - <c>SUBSCRIPTION_ITEM</c>: Applies to a specific item within a subscription. - <c>INVOICE</c>: Applies to an entire invoice. - <c>INVOICE_LINE_ITEM</c>: Applies to a specific line item on an invoice.</summary>
    [JsonProperty("applied_to")]
    public string? AppliedTo { get; set; }

    /// <summary>ID of the specific target object the discount is applied to. Must correspond to the object type defined in applied_to.</summary>
    [JsonProperty("applied_to_id")]
    public string? AppliedToId { get; set; }

    /// <summary>The ID of the billing customer to whom the coupon is applied.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The ID of the Checkout where this discount was redeemed, if applicable.</summary>
    [JsonProperty("checkout_id")]
    public string? CheckoutId { get; set; }

    /// <summary>Time when the Discount was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of <c>amount_off</c> when <c>discount_model</c> is <c>FLAT</c>.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Specified how to calculate the discount amount when applied, one of - <c>FLAT</c>: fixed amount off. - <c>PERCENTAGE</c>: percentage off.</summary>
    /// <seealso cref="DiscountModel"/>
    [JsonProperty("discount_model")]
    public string? DiscountModel { get; set; }

    /// <summary>The duration of the discount to apply, when <c>duration_type</c> is <c>CUSTOM</c>. <c>null</c> if <c>duration_type</c> is <c>ONCE</c> or <c>INDEFINITELY</c>.</summary>
    [JsonProperty("duration")]
    public CouponDuration? Duration { get; set; }

    /// <summary>Determines how long the coupon's discount remains active after being applied. Possible values: - <c>ONCE</c>: Applies only to the first charge of a subscription or a one-off invoice. - <c>CUSTOM</c>: Applies to all charges within a specified number of billing cycles, as defined by duration. - <c>INDEFINITELY</c>: Applies to all future charges for the subscription until it is removed.</summary>
    [JsonProperty("duration_type")]
    public string? DurationType { get; set; }

    /// <summary>The timestamp when the discount expires. Present only when the associated coupon's duration_type is CUSTOM.</summary>
    [JsonProperty("ends_at")]
    public string? EndsAt { get; set; }

    /// <summary>ID of the Discount object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Name of the discount. For discounts created from a coupon, defaults to the coupon name at creation time.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The percentage between 0 to 100 to be applied to deduct when <c>discount_model</c> is <c>PERCENTAGE</c>.</summary>
    [JsonProperty("percentage_off")]
    public decimal? PercentageOff { get; set; }

    /// <summary>Source of the Discount. Possible values: - <c>COUPON</c>: the discount is applied through a coupon.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>ID of the creating source, e.g. is the ID of the coupon if source = COUPON.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>Time when the discount takes effect. For discounts applied to a subscription or subscription item, this corresponds to the start date of the first billing period.</summary>
    [JsonProperty("starts_at")]
    public string? StartsAt { get; set; }

    /// <summary>Time when the Discount was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

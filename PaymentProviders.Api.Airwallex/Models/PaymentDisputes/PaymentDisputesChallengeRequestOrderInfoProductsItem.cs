using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentDisputesChallengeRequestOrderInfoProductsItem
{
    /// <summary>Product category at the merchant store, such as home furnishings, pet supplies, apparel and accessories.</summary>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>Merchant’s product identifier code. Maximum of 128 characters.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Product description. Maximum of 500 characters.</summary>
    [JsonProperty("desc")]
    public string? Desc { get; set; }

    /// <summary>The effective end time of the product, only applicable when product type is <c>intangible_good</c>. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("effective_end_at")]
    public string? EffectiveEndAt { get; set; }

    /// <summary>The effective start time of the product, only applicable when product type is <c>intangible_good</c>. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("effective_start_at")]
    public string? EffectiveStartAt { get; set; }

    /// <summary>The preview image url for this product, which is usually displayed as thumbnail in the order details.</summary>
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>Name of the product. Maximum of 255 characters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Seller info of the purchase order.</summary>
    [JsonProperty("seller")]
    public PaymentDisputesChallengeRequestOrderInfoProductsItemSeller? Seller { get; set; }

    /// <summary>Stock keeping unit. A unique identifier assigned by the merchant to identify and track this specific product. Maximum of 128 characters.</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>Type of product, such as <c>physical_good</c>, <c>intangible_good</c>, or <c>service</c>. Maximum of 128 characters.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Product unit price.</summary>
    [JsonProperty("unit_price")]
    public decimal? UnitPrice { get; set; }

    /// <summary>The url that links to the product page at merchant site.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

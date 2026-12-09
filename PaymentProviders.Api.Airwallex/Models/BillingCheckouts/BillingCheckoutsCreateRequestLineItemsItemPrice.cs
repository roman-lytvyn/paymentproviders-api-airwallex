using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>One-time price definition following the same schema as the Price resource. Exactly one of <c>price_id</c> or <c>price</c> is required. Only applicable to <c>PAYMENT</c> mode.</summary>
public class BillingCheckoutsCreateRequestLineItemsItemPrice
{
    /// <summary>Currency of the price (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Price description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The fixed amount to be charged. Only required when the pricing model is <c>FLAT</c>.</summary>
    [JsonProperty("flat_amount")]
    public decimal? FlatAmount { get; set; }

    /// <summary>Custom key-value pairs attached to the price.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Specify how to calculate the total billing amount when a quantity is provided. One of - <c>FLAT</c>: a fixed price. - <c>PER_UNIT</c>: a fixed price per unit quantity. Defaults to <c>PER_UNIT</c>.</summary>
    [JsonProperty("pricing_model")]
    public string? PricingModel { get; set; }

    /// <summary>One-time product definition following the same schema as the Product. Exactly one of <c>product_id</c> or <c>product</c> is required.</summary>
    [JsonProperty("product")]
    public BillingCheckoutsCreateRequestLineItemsItemPriceProduct? Product { get; set; }

    /// <summary>ID of the Product object. Exactly one of <c>product_id</c> or <c>product</c> is required.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>Whether the price includes tax. Defaults to <c>false</c>.</summary>
    [JsonProperty("tax_included")]
    public bool? TaxIncluded { get; set; }

    /// <summary>The amount to be charged per product unit. Only required when the pricing model is <c>PER_UNIT</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }
}

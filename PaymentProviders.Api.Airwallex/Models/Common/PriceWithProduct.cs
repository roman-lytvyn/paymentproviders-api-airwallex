using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Price subscribed by the customer.</summary>
public class PriceWithProduct
{
    /// <summary><c>true</c> if the price is available for new purchases, <c>false</c> otherwise.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Indicates when should the price be billed, one of - <c>IN_ADVANCE</c>: billed at the beginning of the billing cycle. - <c>IN_ARREARS</c>: billed at the end of the billing cycle.</summary>
    [JsonProperty("billing_type")]
    public string? BillingType { get; set; }

    /// <summary>Time when the price was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of the price (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Price description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The fixed amount to be charged. Only required when the pricing model is <c>FLAT</c>.</summary>
    [JsonProperty("flat_amount")]
    public decimal? FlatAmount { get; set; }

    /// <summary>ID of the Price object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Defines how quantity is grouped into billable lots. The unit_amount is then applied per lot. If not set, quantity is treated as the number of billable lots. Only applicable for <c>PER_UNIT</c> price.</summary>
    [JsonProperty("lot")]
    public PriceLot? Lot { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>ID of the Meter object specifying how to calculate the usage for this price.</summary>
    [JsonProperty("meter_id")]
    public string? MeterId { get; set; }

    /// <summary>Specify how to determine the quantity of the product used in each billing cycle for subscription payments. <c>true</c> if the quantity is dynamically determined during the billing cycle. The merchant should call the Ingest Usage Events API to submit usage data when the product is used. <c>false</c> if the quantity is determined when creating a subscription.</summary>
    [JsonProperty("metered")]
    public bool? Metered { get; set; }

    /// <summary>Specify how to calculate the total billing amount when a quantity is provided. One of - <c>FLAT</c>: a fixed price. - <c>PER_UNIT</c>: a fixed price per unit quantity. - <c>VOLUME</c>: the unit price is based on which tier the total quantity falls in. - <c>GRADUATED</c>: the unit price changes as the quantity increases.</summary>
    [JsonProperty("pricing_model")]
    public string? PricingModel { get; set; }

    /// <summary>Details of the Product object this price is associated with.</summary>
    [JsonProperty("product")]
    public ProductResponse? Product { get; set; }

    /// <summary>ID of the Product object this price is associated with.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>The frequency at which the price is charged. null for one-time charge.</summary>
    [JsonProperty("recurring")]
    public PriceRecurring? Recurring { get; set; }

    /// <summary>Whether the price includes tax.</summary>
    [JsonProperty("tax_included")]
    public bool? TaxIncluded { get; set; }

    /// <summary>List of quantity-based pricing tiers for this price. Required when the pricing model is <c>VOLUME</c> or <c>GRADUATED</c>.</summary>
    [JsonProperty("tiers")]
    public List<PriceTier>? Tiers { get; set; }

    /// <summary>One of <c>ONE_OFF</c> or <c>RECURRING</c> depending on whether the price is for a one-off purchase or a recurring (subscription) purchase.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The amount to be charged per product unit. Only required when the pricing model is <c>PER_UNIT</c>.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>Description of the billable unit for the price.</summary>
    [JsonProperty("unit_description")]
    public string? UnitDescription { get; set; }

    /// <summary>Time when the price was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

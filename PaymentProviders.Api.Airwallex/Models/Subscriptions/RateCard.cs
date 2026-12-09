using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Represents a versioned container for multi-dimensional pricing that groups multiple Rate Card Items by dimension combinations under a shared set of billing fields.</summary>
public class RateCard
{
    /// <summary><c>true</c> if the rate card is available for new purchases, <c>false</c> otherwise.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Time when this rate card was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of the items of this rate card (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Rate card description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>ID of the Rate Card object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>ID of the Meter object specifying how to calculate the usage for the items of this rate card.</summary>
    [JsonProperty("meter_id")]
    public string? MeterId { get; set; }

    /// <summary>Rate card name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>ID of the Product object this rate card is associated with.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>The frequency at which the items of this rate card are charged.</summary>
    [JsonProperty("recurring")]
    public SubscriptionRecurring? Recurring { get; set; }

    /// <summary>Whether the item prices include tax.</summary>
    [JsonProperty("tax_included")]
    public bool? TaxIncluded { get; set; }

    /// <summary>Time when this rate card was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

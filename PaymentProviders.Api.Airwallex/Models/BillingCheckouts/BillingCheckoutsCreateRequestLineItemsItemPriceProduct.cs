using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>One-time product definition following the same schema as the Product. Exactly one of <c>product_id</c> or <c>product</c> is required.</summary>
public class BillingCheckoutsCreateRequestLineItemsItemPriceProduct
{
    /// <summary>Product description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Product name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The tax category of the product.</summary>
    [JsonProperty("tax_code")]
    public string? TaxCode { get; set; }

    /// <summary>Product unit.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }
}

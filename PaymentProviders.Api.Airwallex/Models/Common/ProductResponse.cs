using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the Product object this price is associated with.</summary>
public class ProductResponse
{
    /// <summary><c>true</c> if the product is available for new purchases, <c>false</c> otherwise.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Time when this product was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Product description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>ID of the Product object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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

    /// <summary>Time when this product was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

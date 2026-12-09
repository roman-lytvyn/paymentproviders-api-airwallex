using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ProductsCreateRequest
{
    /// <summary><c>true</c> if the product is available for new purchases, <c>false</c> otherwise. Defaults to <c>true</c>.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Product description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Product name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The tax category of the product. Select the category that best describes this product to ensure accurate tax calculation. Learn more about tax categories.</summary>
    [JsonProperty("tax_code")]
    public string? TaxCode { get; set; }

    /// <summary>Product unit.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }
}

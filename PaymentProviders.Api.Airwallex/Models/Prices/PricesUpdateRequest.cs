using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PricesUpdateRequest
{
    /// <summary><c>true</c> if the price is available for new purchases, <c>false</c> otherwise.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Price description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

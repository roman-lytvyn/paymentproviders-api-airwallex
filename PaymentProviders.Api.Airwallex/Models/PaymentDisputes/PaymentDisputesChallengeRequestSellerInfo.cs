using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Seller information. Applicable when Payment Dispute stage is <c>RFI</c>.</summary>
public class PaymentDisputesChallengeRequestSellerInfo
{
    /// <summary>Seller name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Store name.</summary>
    [JsonProperty("store_name")]
    public string? StoreName { get; set; }

    /// <summary>Store physical address.</summary>
    [JsonProperty("store_physical_address")]
    public string? StorePhysicalAddress { get; set; }

    /// <summary>Store URL.</summary>
    [JsonProperty("store_url")]
    public string? StoreUrl { get; set; }
}

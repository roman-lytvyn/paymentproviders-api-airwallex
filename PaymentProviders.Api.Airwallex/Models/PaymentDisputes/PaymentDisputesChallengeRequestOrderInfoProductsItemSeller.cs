using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Seller info of the purchase order.</summary>
public class PaymentDisputesChallengeRequestOrderInfoProductsItemSeller
{
    /// <summary>The identifier of the seller in the merchant's system.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>The name of the seller in the merchant's system.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}

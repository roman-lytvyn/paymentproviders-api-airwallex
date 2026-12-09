using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Shopper details. Will be used for shopper identity check.</summary>
public class CustomsDeclarationsCreateRequestShopperDetails
{
    /// <summary>Mainland China unique identifier of the shopper.</summary>
    [JsonProperty("shopper_id")]
    public string? ShopperId { get; set; }

    /// <summary>Name of the shopper in simplified Chinese.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

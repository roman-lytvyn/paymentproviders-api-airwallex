using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestOrderSellersItem
{
    /// <summary>The additional information of the seller in the merchant's system for risk analysis.</summary>
    [JsonProperty("additional_info")]
    public PaymentIntentsCreateRequestOrderSellersItemAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>The business information of the seller in the merchant's system for risk analysis.</summary>
    [JsonProperty("business_info")]
    public PaymentIntentsCreateRequestOrderSellersItemBusinessInfo? BusinessInfo { get; set; }

    /// <summary>The identifier of the seller in the merchant's system. Maximum length is 64.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>The name of the seller in the merchant's system. Maximum length is 100.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}

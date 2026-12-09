using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedIssuingNotifyThreedsRequest
{
    /// <summary>Card Number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Merchant Description.</summary>
    [JsonProperty("merchant_info")]
    public SimulatedIssuingNotifyThreedsRequestMerchantInfo? MerchantInfo { get; set; }
}

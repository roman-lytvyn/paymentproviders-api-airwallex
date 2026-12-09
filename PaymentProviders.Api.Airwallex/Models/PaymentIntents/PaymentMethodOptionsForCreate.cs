using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Options for Payment Method.</summary>
public class PaymentMethodOptionsForCreate
{
    /// <summary>The Payment Method options for card.</summary>
    [JsonProperty("card")]
    public CardOptionsForCreate? Card { get; set; }

    /// <summary>The Payment Method options for wechatpay.</summary>
    [JsonProperty("wechatpay")]
    public WeChatPayOptions? Wechatpay { get; set; }
}

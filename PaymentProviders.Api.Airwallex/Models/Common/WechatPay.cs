using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>WeChat Pay information.</summary>
public class WechatPay
{
    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The specific Wechat Pay flow to use. One of <c>qrcode</c>, <c>official_account</c>, <c>mobile_app</c>, <c>mobile_web</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }
}

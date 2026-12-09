using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>WeChat Pay information. This must be provided if <c>type</c> is set to <c>wechatpay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodWechatpay
{
    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The specific WeChat Pay flow to use. One of <c>qrcode</c>, <c>official_account</c>, <c>mini_program</c>, <c>mobile_app</c>, <c>mobile_web</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>Required when <c>flow</c> is <c>mini_program</c>.</summary>
    [JsonProperty("open_id")]
    public string? OpenId { get; set; }
}

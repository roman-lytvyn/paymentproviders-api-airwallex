using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Alipay CN information. This must be provided if <c>type</c> is set to <c>alipaycn</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodAlipaycn
{
    /// <summary>One of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>, <c>mini_program</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>Required when <c>flow</c> is <c>mobile_web</c>, <c>mobile_app</c> or <c>mini_program</c>. One of <c>ios</c>, <c>android</c>.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }

    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }
}

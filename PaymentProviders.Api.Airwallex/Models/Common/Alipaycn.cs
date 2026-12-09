using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Alipay CN information.</summary>
public class Alipaycn
{
    /// <summary>One of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>, <c>mini_program</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>ios, android.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }

    /// <summary>Alipay's User Login Id (Shopper) for Payment Consent Verification.</summary>
    [JsonProperty("shopper_login_id")]
    public string? ShopperLoginId { get; set; }

    /// <summary>Unique identifier of a user in payment method provider side. Only present after the payment has been completed or the consent has been verified.</summary>
    [JsonProperty("user_id")]
    public string? UserId { get; set; }

    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }
}

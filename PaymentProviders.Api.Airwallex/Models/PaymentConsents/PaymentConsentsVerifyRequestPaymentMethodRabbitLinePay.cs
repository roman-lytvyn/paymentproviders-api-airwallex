using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Rabbit LINE Pay information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodRabbitLinePay
{
    /// <summary>Refer to the specification above.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>One of <c>ios</c>, <c>android</c>. <c>os_type</c> must be set when <c>flow</c> is <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }
}

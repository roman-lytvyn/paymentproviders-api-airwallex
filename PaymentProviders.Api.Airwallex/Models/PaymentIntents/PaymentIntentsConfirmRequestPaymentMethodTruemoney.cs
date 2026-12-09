using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Truemoney information. This must be provided if <c>type</c> is set to <c>truemoney</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodTruemoney
{
    /// <summary>One of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>Required when <c>flow</c> is <c>mobile_web</c> or <c>mobile_app</c>. One of <c>ios</c>, <c>android</c>.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }
}

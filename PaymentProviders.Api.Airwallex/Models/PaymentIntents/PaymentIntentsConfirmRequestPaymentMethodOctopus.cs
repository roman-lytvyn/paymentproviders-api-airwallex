using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Octopus method information. It takes effect when <c>type</c> is set to <c>octopus</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOctopus
{
    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Payment flow type. One of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>. Required when channel is not <c>pos</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>OS type. Required when <c>flow</c> is <c>mobile_app</c> or <c>mobile_web</c>. One of <c>ios</c>, <c>android</c>.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }
}

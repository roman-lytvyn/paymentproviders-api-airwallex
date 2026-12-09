using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Pay Now information. It takes effect when <c>type</c> is set to <c>pay_now</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPayNow
{
    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

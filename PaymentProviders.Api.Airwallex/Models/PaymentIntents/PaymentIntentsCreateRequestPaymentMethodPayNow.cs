using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Pay now information. This must be provided if <c>type</c> is set to <c>pay_now</c>.</summary>
public class PaymentIntentsCreateRequestPaymentMethodPayNow
{
    /// <summary>Payment channel. Default: <c>ecom</c>.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

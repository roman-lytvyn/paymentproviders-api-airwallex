using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Grab Pay information. It takes effect when <c>type</c> is set to <c>grabpay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGrabpay
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

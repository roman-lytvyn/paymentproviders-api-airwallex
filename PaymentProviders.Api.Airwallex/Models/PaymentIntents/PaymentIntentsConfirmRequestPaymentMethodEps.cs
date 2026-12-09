using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>EPS information. It takes effect when <c>type</c> is set to <c>eps</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodEps
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

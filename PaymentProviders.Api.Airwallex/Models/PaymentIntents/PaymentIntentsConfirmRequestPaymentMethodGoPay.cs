using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Go Pay information. It takes effect when <c>type</c> is set to <c>go_pay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGoPay
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

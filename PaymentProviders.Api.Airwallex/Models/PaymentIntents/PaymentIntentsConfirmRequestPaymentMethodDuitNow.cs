using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Duit Now information. It takes effect when <c>type</c> is set to <c>duit_now</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodDuitNow
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

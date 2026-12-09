using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>My Bank information. This must be provided if <c>type</c> is set to <c>mybank</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodMybank
{
    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>BLIK information. This must be provided if <c>type</c> is set to <c>blik</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodBlik
{
    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

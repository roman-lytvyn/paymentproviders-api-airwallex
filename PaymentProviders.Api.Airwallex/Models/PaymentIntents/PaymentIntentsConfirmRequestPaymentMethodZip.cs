using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Zip information. This must be provided if <c>type</c> is set to <c>zip</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodZip
{
    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

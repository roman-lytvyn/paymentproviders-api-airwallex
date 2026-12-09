using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Perlas terminals information. This must be provided if <c>type</c> is set to <c>perlas_terminals</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPerlasTerminals
{
    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

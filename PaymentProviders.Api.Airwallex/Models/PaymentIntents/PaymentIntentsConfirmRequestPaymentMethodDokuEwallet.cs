using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Doku E-Wallet information. This must be provided if <c>type</c> is set to <c>doku_ewallet</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodDokuEwallet
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

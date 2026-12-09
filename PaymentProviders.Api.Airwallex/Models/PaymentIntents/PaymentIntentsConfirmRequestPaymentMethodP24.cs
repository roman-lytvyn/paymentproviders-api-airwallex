using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>P24 information. This must be provided if <c>type</c> is set to <c>p24</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodP24
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>OVO information. It takes effect when <c>type</c> is set to <c>ovo</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOvo
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper. If provided, it must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

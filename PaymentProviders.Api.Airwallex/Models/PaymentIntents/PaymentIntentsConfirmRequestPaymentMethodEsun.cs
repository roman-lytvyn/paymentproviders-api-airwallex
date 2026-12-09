using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>ESUN information. It takes effect when <c>type</c> is set to <c>esun</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodEsun
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>Phone number of the shopper.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

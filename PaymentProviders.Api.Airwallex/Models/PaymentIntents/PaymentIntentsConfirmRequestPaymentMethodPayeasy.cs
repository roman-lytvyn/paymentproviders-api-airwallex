using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Pay Easy information. This must be provided if <c>type</c> is set to <c>payeasy</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPayeasy
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>Phone number of the shopper. Must be 10-11 digits of numbers.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

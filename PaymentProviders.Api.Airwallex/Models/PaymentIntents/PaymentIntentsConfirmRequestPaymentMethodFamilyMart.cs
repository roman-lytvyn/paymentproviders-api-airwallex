using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Family Mart information. It takes effect when <c>type</c> is set to <c>family_mart</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodFamilyMart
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

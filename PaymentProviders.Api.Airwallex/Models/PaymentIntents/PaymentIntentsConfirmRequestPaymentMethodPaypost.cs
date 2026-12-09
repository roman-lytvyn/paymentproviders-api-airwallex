using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Pay Post information. This must be provided if <c>type</c> is set to <c>paypost</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPaypost
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

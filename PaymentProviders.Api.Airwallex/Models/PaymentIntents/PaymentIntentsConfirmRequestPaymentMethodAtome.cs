using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Atome information. This must be provided if <c>type</c> is set to <c>atome</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodAtome
{
    /// <summary>Customer's mobile number, formatted in E.164 standard.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

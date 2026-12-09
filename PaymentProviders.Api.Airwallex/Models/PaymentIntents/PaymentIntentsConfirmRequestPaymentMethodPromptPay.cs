using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Prompt Pay information. It takes effect when <c>type</c> is set to <c>prompt_pay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPromptPay
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tabby method information. This must be provided if <c>type</c> is set to <c>tabby</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodTabby
{
    /// <summary>The ISO 639-1 alpha-2 language code. Default value is <c>en</c>. Besides <c>en</c>, you can choose <c>ar</c>.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>The email of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>The phone of the shopper.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

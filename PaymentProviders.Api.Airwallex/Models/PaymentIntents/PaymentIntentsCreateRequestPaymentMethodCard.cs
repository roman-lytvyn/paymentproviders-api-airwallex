using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information required for online card transactions. This must be provided if <c>type</c> is set to <c>card</c>.</summary>
public class PaymentIntentsCreateRequestPaymentMethodCard
{
    /// <summary>Additional information of external network token requestor. Should be provided when number_type is <c>EXTERNAL_NETWORK_TOKEN</c>.</summary>
    [JsonProperty("additional_info")]
    public PaymentIntentsCreateRequestPaymentMethodCardAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentIntentsCreateRequestPaymentMethodCardBilling? Billing { get; set; }

    /// <summary>The cryptogram value. Must be provided if card.number_type is <c>EXTERNAL_NETWORK_TOKEN</c>. Maximum length is 28.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>CVC code of this card. Required for all transactions except merchant initiated transactions and network tokenized transactions.</summary>
    [JsonProperty("cvc")]
    public string? Cvc { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Authentication data from an external 3D-Secure provider (3RI for MIT subsequent transaction).</summary>
    [JsonProperty("external_three_ds")]
    public PaymentIntentsCreateRequestPaymentMethodCardExternalThreeDs? ExternalThreeDs { get; set; }

    /// <summary>Information for Korean Card.</summary>
    [JsonProperty("korean_card")]
    public PaymentIntentsCreateRequestPaymentMethodCardKoreanCard? KoreanCard { get; set; }

    /// <summary>Card holder name. Maximum length is 128.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of the number. One of <c>PAN</c>, <c>EXTERNAL_NETWORK_TOKEN</c>. Default: <c>PAN</c>.</summary>
    [JsonProperty("number_type")]
    public string? NumberType { get; set; }
}

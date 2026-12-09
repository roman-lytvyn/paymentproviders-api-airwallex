using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card information.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodCard
{
    /// <summary>Additional information of external network token requestor. Should be provided when number_type is <c>EXTERNAL_NETWORK_TOKEN</c>.</summary>
    [JsonProperty("additional_info")]
    public PaymentConsentsVerifyRequestPaymentMethodCardAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentConsentsVerifyRequestPaymentMethodCardBilling? Billing { get; set; }

    /// <summary>The cryptogram value. Must be provided if <c>card.number_type</c> is <c>EXTERNAL_NETWORK_TOKEN</c>. Maximum length is 28.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>CVC of this card. Required except using external network tokenized.</summary>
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
    public PaymentConsentsVerifyRequestPaymentMethodCardExternalThreeDs? ExternalThreeDs { get; set; }

    /// <summary>Card holder name. Maximum length is 128.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of the number. One of <c>PAN</c>, <c>EXTERNAL_NETWORK_TOKEN</c>. Default: <c>PAN</c>.</summary>
    [JsonProperty("number_type")]
    public string? NumberType { get; set; }

    /// <summary>Set it to <c>FORCE_3DS</c> if you want to enforce 3DS with our 3DS provider. Set it to EXTERNAL_3DS if you want to use your own 3DS provider, in this case <c>payment_method_options.card.external_three_ds</c> should be provided in the confirm request. Set it to SKIP_3DS if you want to skip 3DS regardless of the risk score. <c>null</c> by default.</summary>
    [JsonProperty("three_ds_action")]
    public string? ThreeDsAction { get; set; }
}

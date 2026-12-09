using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Applepay information. This must be provided if <c>type</c> is set to <c>applepay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodApplepay
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentIntentsConfirmRequestPaymentMethodApplepayBilling? Billing { get; set; }

    /// <summary>Payment data from Apple Pay Payment Token.</summary>
    [JsonProperty("encrypted_payment_token")]
    public string? EncryptedPaymentToken { get; set; }

    /// <summary>Type of the payment data details. One of <c>tokenized_card</c> or <c>encrypted_payment_token</c>.</summary>
    [JsonProperty("payment_data_type")]
    public string? PaymentDataType { get; set; }

    /// <summary>Payment data with the tokenized card details.</summary>
    [JsonProperty("tokenized_card")]
    public PaymentIntentsConfirmRequestPaymentMethodApplepayTokenizedCard? TokenizedCard { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Googlepay information. This must be provided if <c>type</c> is set to <c>googlepay</c>.</summary>
public class PaymentIntentsCreateRequestPaymentMethodGooglepay
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentIntentsCreateRequestPaymentMethodGooglepayBilling? Billing { get; set; }

    /// <summary>A UTF-8 encoded, serialized JSON object with the keys specified.</summary>
    [JsonProperty("encrypted_payment_token")]
    public string? EncryptedPaymentToken { get; set; }

    /// <summary>Type of the payment data details. One of <c>tokenized_card</c> or <c>encrypted_payment_token</c>.</summary>
    [JsonProperty("payment_data_type")]
    public string? PaymentDataType { get; set; }

    /// <summary>Payment data with the tokenized card details.</summary>
    [JsonProperty("tokenized_card")]
    public PaymentIntentsCreateRequestPaymentMethodGooglepayTokenizedCard? TokenizedCard { get; set; }
}

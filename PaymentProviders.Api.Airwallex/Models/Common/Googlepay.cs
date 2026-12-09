using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Google pay information.</summary>
public class Googlepay
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public Billing? Billing { get; set; }

    /// <summary>Identifier used to link the transaction to the original or previous transaction in a subscription or card-on-file chain. Currently supported only for Mastercard.</summary>
    [JsonProperty("lifecycle_id")]
    public string? LifecycleId { get; set; }

    /// <summary>Type of the payment data details. One of <c>tokenized_card</c> or <c>encrypted_payment_token</c>.</summary>
    [JsonProperty("payment_data_type")]
    public string? PaymentDataType { get; set; }

    /// <summary>Payment data with the tokenized card details.</summary>
    [JsonProperty("tokenized_card")]
    public TokenizedCard? TokenizedCard { get; set; }
}

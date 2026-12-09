using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DigitalWalletTokensLifecycleRequest
{
    /// <summary>Required when <c>operation_type</c> is <c>CALL_CENTER_ACTIVATION</c> and ignored for all other operations. A reference of up to 8 characters, captured when the cardholder's identity is verified by the Airwallex call center, that serves as a record that the activation was approved through that process. It is not validated and does not affect the outcome of the request.</summary>
    [JsonProperty("activation_code")]
    public string? ActivationCode { get; set; }

    /// <summary>Optional free-text reason for the operation, recorded for audit purposes. For example, 'Suspended due to lost device'.</summary>
    [JsonProperty("operation_reason")]
    public string? OperationReason { get; set; }

    /// <summary>The operation to perform on the token.</summary>
    /// <seealso cref="DigitalWalletTokensLifecycleRequestOperationType"/>
    [JsonProperty("operation_type")]
    public string? OperationType { get; set; }
}

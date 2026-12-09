using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication data which contains AVS result, CVC result, three domain secure result and fraud evaluation result.</summary>
public class AuthenticationData
{
    /// <summary>The method used to authenticate this transaction. Possible values: passkey, 3ds, none.</summary>
    [JsonProperty("authentication_type")]
    public string? AuthenticationType { get; set; }

    /// <summary>AVS result.</summary>
    [JsonProperty("avs_result")]
    public string? AvsResult { get; set; }

    /// <summary>CVC result.</summary>
    [JsonProperty("cvc_result")]
    public string? CvcResult { get; set; }

    /// <summary>3DS data.</summary>
    [JsonProperty("ds_data")]
    public DsData? DsData { get; set; }

    /// <summary>Fraud data.</summary>
    [JsonProperty("fraud_data")]
    public FraudData? FraudData { get; set; }

    /// <summary>Status of payment passkey setup for the card/device used in the transaction, during cardholder authentication. Possible values: <c>SETUP_COMPLETED</c>, <c>ALREADY_SETUP</c>, <c>FAILED_TO_SETUP</c>, <c>NOT_TRIGGERED</c> - <c>SETUP_COMPLETED</c>: Payment passkey was successfully set up. - <c>ALREADY_SETUP</c>: Payment passkey was already set up for this card/device combination in a previous transaction. - <c>FAILED_TO_SETUP</c>: Attempted to set up a payment passkey, but the setup failed. - <c>NOT_TRIGGERED</c>: Payment passkey setup was not supported or not applicable for this transaction (transaction was not processed via the passkey flow).</summary>
    [JsonProperty("passkey_setup_status")]
    public string? PasskeySetupStatus { get; set; }

    /// <summary>SCA exemption indicators for this transaction.</summary>
    [JsonProperty("sca_exemption")]
    public ScaExemption? ScaExemption { get; set; }
}

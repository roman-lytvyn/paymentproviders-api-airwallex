using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication data from an external 3D-Secure provider. Only applicable when Google Pay <c>PAN_ONLY</c> authentication method is used.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodGooglepayExternalThreeDs
{
    /// <summary>Authentication value, will be used to provide proof of authentication for 3DS v2.</summary>
    [JsonProperty("authentication_value")]
    public string? AuthenticationValue { get; set; }

    /// <summary>UUID assigned by the Directory Server to identify a single transaction for 3DS v2.</summary>
    [JsonProperty("ds_transaction_id")]
    public string? DsTransactionId { get; set; }

    /// <summary>Electronic Commerce Indicator provided by the ACS or DS to indicate the results of the attempt to authenticate the Cardholder.</summary>
    [JsonProperty("eci")]
    public string? Eci { get; set; }

    /// <summary>Add the SCA exemptions if your 3DS provider decides any exemptions are applicable. One of <c>TRA</c>, <c>LVP</c>, <c>ANONYMOUS</c>.</summary>
    [JsonProperty("three_ds_exemption")]
    public string? ThreeDsExemption { get; set; }

    /// <summary>UUID assigned by the 3DS server to identify a single transaction for 3DS v2.</summary>
    [JsonProperty("three_ds_server_transaction_id")]
    public string? ThreeDsServerTransactionId { get; set; }

    /// <summary>3DS version in the format major.minor.patch.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}

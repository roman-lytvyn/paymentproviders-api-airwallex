using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information of external network token requestor. Should be provided when number_type is <c>EXTERNAL_NETWORK_TOKEN</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCardAdditionalInfo
{
    /// <summary>Merchant Verification Value (Provided by VISA during onboarding) or MasterCard Assigned ID (Provided by MasterCard during onboarding).</summary>
    [JsonProperty("merchant_verification_value")]
    public string? MerchantVerificationValue { get; set; }

    /// <summary>Token requestor unique identifier (Provided by card schemes during onboarding).</summary>
    [JsonProperty("token_requestor_id")]
    public string? TokenRequestorId { get; set; }
}

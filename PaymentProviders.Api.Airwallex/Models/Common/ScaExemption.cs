using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ScaExemption
{
    /// <summary>The SCA exemption type actually applied by Airwallex in the authorization request sent downstream. If this field is <c>null</c>, SCA exemption was not applied. Possible values: <c>LOW_RISK_TRANSACTION</c>, <c>LOW_VALUE</c>, <c>SECURE_CORPORATE_PAYMENT</c>.</summary>
    [JsonProperty("applied_exemption")]
    public string? AppliedExemption { get; set; }

    /// <summary>The SCA exemption type requested by the merchant for Airwallex to use. Possible values: <c>LOW_RISK_TRANSACTION</c>, <c>LOW_VALUE</c>, <c>SECURE_CORPORATE_PAYMENT</c>, <c>ANONYMOUS</c>.</summary>
    [JsonProperty("requested_exemption")]
    public string? RequestedExemption { get; set; }
}

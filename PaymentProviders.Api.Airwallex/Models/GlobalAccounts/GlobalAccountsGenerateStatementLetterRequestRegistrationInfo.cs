using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>If account statement type is one of <c>AMAZON</c>, <c>EBAY</c>, <c>COUPANG</c>, the registration info field is required.</summary>
public class GlobalAccountsGenerateStatementLetterRequestRegistrationInfo
{
    /// <summary>I confirm that the details are correct and match the details I provided to and appear on the platform. I agree and acknowledge that Airwallex will be relying on this information and my confirmation in the future, including for issuing account statements for platform. This flag must be <c>true</c>.</summary>
    [JsonProperty("agreement")]
    public bool? Agreement { get; set; }

    /// <summary>Registered address info.</summary>
    [JsonProperty("registered_address")]
    public GlobalAccountsGenerateStatementLetterRequestRegistrationInfoRegisteredAddress? RegisteredAddress { get; set; }

    /// <summary>Registered email.</summary>
    [JsonProperty("registered_email")]
    public string? RegisteredEmail { get; set; }

    /// <summary>Registered owner/company name.</summary>
    [JsonProperty("registered_name")]
    public string? RegisteredName { get; set; }
}

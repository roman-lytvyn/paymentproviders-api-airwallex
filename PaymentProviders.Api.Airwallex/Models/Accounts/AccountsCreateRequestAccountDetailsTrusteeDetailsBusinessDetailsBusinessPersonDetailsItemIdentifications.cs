using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card.</summary>
public class AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentifications
{
    /// <summary>Details of the primary identification.</summary>
    [JsonProperty("primary")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsPrimary? Primary { get; set; }

    /// <summary>Details of the secondary identity verification.</summary>
    [JsonProperty("secondary")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondary? Secondary { get; set; }
}

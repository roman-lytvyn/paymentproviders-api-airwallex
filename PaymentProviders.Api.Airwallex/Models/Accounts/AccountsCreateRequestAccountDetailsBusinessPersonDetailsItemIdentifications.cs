using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card. Required for all persons except director-only persons in AU/NZ, or when deferred identity verification is enabled.</summary>
public class AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentifications
{
    /// <summary>Required when identifications is provided. Details of the primary identification.</summary>
    [JsonProperty("primary")]
    public AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimary? Primary { get; set; }

    /// <summary>Details of the secondary identity verification.</summary>
    [JsonProperty("secondary")]
    public AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondary? Secondary { get; set; }
}

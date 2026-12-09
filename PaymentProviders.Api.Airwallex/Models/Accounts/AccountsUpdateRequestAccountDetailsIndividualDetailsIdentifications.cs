using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card.</summary>
public class AccountsUpdateRequestAccountDetailsIndividualDetailsIdentifications
{
    [JsonProperty("primary")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimary? Primary { get; set; }

    [JsonProperty("secondary")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsSecondary? Secondary { get; set; }
}

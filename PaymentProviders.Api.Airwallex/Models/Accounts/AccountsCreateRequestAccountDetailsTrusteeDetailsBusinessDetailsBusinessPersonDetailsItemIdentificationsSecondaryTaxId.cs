using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax unique identifier.</summary>
public class AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondaryTaxId
{
    /// <summary>Tax unique identifier number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Tax unique identifier type.</summary>
    /// <seealso cref="AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondaryTaxIdType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax unique identifier.</summary>
public class AccountsCreateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryTaxId
{
    /// <summary>Tax unique identifier number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of Tax unique identifier commonly used in the selected country.</summary>
    /// <seealso cref="AccountsCreateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryTaxIdType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateRequestAccountDetailsIndividualDetailsOtherNamesItem
{
    /// <summary>First name (given name) of the individual person if different.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name (family name) of the individual person if different.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Middle name of the individual person if different.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }
}

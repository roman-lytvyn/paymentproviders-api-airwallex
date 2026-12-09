using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Canada bank information.</summary>
public class LinkedAccountsCreateRequestCaBank
{
    /// <summary>Name of the external bank account owner.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>External bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestCaBankEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>Institution number.</summary>
    [JsonProperty("institution_number")]
    public string? InstitutionNumber { get; set; }

    /// <summary>Branch transit number.</summary>
    [JsonProperty("transit_number")]
    public string? TransitNumber { get; set; }
}

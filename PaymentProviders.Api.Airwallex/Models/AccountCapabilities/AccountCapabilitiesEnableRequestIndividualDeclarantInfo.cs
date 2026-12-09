using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Declarant info as an individual.</summary>
public class AccountCapabilitiesEnableRequestIndividualDeclarantInfo
{
    /// <summary>Details of Bank belong to the person assigned by <c>person_id</c>.</summary>
    [JsonProperty("bank_details")]
    public AccountCapabilitiesEnableRequestIndividualDeclarantInfoBankDetails? BankDetails { get; set; }

    /// <summary>Declarant's personal email.</summary>
    [JsonProperty("contact_email")]
    public string? ContactEmail { get; set; }

    /// <summary>Unique identifier of the legal representative or beneficial owner.</summary>
    [JsonProperty("person_id")]
    public string? PersonId { get; set; }
}

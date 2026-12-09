using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Canada institution number information.</summary>
public class BankAccountCAInstitutionNumber
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Institution number.</summary>
    [JsonProperty("institution_number")]
    public string? InstitutionNumber { get; set; }

    /// <summary>Branch transit number.</summary>
    [JsonProperty("transit_number")]
    public string? TransitNumber { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>New Zealand bank information.</summary>
public class NZBank
{
    /// <summary>Name of the external bank account owner.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>External bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch code.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="NZBankEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }
}

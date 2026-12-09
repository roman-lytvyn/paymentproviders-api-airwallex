using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>United States bank information.</summary>
public class LinkedAccountsCreateRequestUsBank
{
    /// <summary>Name of the external bank account owner.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>External bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>External bank account type.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestUsBankAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>ACH routing number.</summary>
    [JsonProperty("ach")]
    public string? Ach { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestUsBankEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>FEDWIRE routing number.</summary>
    [JsonProperty("fedwire")]
    public string? Fedwire { get; set; }
}

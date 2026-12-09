using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Australia bank information.</summary>
public class LinkedAccountsCreateRequestAuBank
{
    /// <summary>Name of the external bank account owner.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>External bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>BSB code.</summary>
    [JsonProperty("bsb")]
    public string? Bsb { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestAuBankEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }
}

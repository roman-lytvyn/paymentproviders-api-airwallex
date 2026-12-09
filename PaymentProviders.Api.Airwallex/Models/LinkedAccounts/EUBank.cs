using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Europe bank information.</summary>
public class EUBank
{
    /// <summary>Name of the external bank account owner.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="EUBankEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>International Bank Account Number.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>SWIFT code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}

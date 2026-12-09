using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Australia NPP PayID information.</summary>
public class LinkedAccountsCreateRequestAuPayid
{
    /// <summary>Identifier of PayID.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestAuPayidAccountIdentifierType"/>
    [JsonProperty("account_identifier_type")]
    public string? AccountIdentifierType { get; set; }

    /// <summary>Currency of your bank account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestAuPayidEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>Australia NPP PayID.</summary>
    [JsonProperty("payid")]
    public string? Payid { get; set; }
}

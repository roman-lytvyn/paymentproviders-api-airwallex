using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Australian NPP PayID information.</summary>
public class BankAccountAUPayid
{
    /// <summary>Identifier of PayID.</summary>
    [JsonProperty("account_identifier_type")]
    public string? AccountIdentifierType { get; set; }

    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>BSB code.</summary>
    [JsonProperty("bsb")]
    public string? Bsb { get; set; }

    /// <summary>Australian NPP PayID.</summary>
    [JsonProperty("payid")]
    public string? Payid { get; set; }
}

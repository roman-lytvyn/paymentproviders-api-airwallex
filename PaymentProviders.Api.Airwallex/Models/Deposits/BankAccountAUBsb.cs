using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Australia BSB information.</summary>
public class BankAccountAUBsb
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>BSB code.</summary>
    [JsonProperty("bsb")]
    public string? Bsb { get; set; }
}

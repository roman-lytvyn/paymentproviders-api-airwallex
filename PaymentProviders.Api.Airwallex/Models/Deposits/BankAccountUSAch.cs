using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>United States ACH information.</summary>
public class BankAccountUSAch
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>ACH routing number.</summary>
    [JsonProperty("ach")]
    public string? Ach { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Philippines bank code information.</summary>
public class BankAccountPHBankCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }
}

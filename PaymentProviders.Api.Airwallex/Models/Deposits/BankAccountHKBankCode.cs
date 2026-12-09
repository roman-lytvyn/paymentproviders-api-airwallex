using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Hong Kong bank code information.</summary>
public class BankAccountHKBankCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch code.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }
}

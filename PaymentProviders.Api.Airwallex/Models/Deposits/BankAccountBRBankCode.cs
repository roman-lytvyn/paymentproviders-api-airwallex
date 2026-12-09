using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Brazil bank code information.</summary>
public class BankAccountBRBankCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>bankCode</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>branchCode</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>ispb code.</summary>
    [JsonProperty("ispb")]
    public string? Ispb { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Mexico bank code information.</summary>
public class BankAccountMXBankCode
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch office code.</summary>
    [JsonProperty("branch_office_code")]
    public string? BranchOfficeCode { get; set; }

    /// <summary>Control digit.</summary>
    [JsonProperty("control_digit")]
    public string? ControlDigit { get; set; }
}

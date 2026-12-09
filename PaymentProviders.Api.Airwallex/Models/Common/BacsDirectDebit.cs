using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>BACS Direct Debit information.</summary>
public class BacsDirectDebit
{
    /// <summary>8 digits number to identify a bank account in the UK.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Account holder's address.</summary>
    [JsonProperty("address")]
    public BacsDirectDebitAddress? Address { get; set; }

    /// <summary>Bank of the account. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Indicate whether the account is a business account.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The result of micro deposit.</summary>
    [JsonProperty("micro_deposit")]
    public MicroDepositResult? MicroDeposit { get; set; }

    /// <summary>Email of the account holder.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Name of the account holder.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }

    /// <summary>6-digit number to identify a bank in the UK.</summary>
    [JsonProperty("sort_code")]
    public string? SortCode { get; set; }
}

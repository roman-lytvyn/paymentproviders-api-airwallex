using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>ACH Direct Debit information.</summary>
public class AchDirectDebit
{
    /// <summary>9-digit number to identify a bank in the US.</summary>
    [JsonProperty("aba_routing_number")]
    public string? AbaRoutingNumber { get; set; }

    /// <summary>4-17 digits number to identify a bank account in the US.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Indicate whether the account is a business account.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The result of micro debit.</summary>
    [JsonProperty("micro_debit")]
    public MicroDebitResult? MicroDebit { get; set; }

    /// <summary>The result of micro deposit.</summary>
    [JsonProperty("micro_deposit")]
    public MicroDepositResult? MicroDeposit { get; set; }

    /// <summary>Email of the account holder.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Name of the account holder.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }
}

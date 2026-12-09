using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>EFT Direct Debit information.</summary>
public class EftDirectDebit
{
    /// <summary>4-17 digits number to identify a bank account in Canada.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Indicate whether the account is a business account.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>3-digit number to identify a bank institution in Canada.</summary>
    [JsonProperty("institution_number")]
    public string? InstitutionNumber { get; set; }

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

    /// <summary>Identify a bank branch transit in Canada.</summary>
    [JsonProperty("transit_number")]
    public string? TransitNumber { get; set; }
}

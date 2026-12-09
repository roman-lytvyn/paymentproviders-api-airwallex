using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>SEPA Direct Debit information.</summary>
public class SepaDirectDebit
{
    /// <summary>Account holder's address.</summary>
    [JsonProperty("address")]
    public SepaDirectDebitAddress? Address { get; set; }

    /// <summary>Bank of the account. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Indicate whether the account is a business account.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>15–34 characters to identify a bank account.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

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

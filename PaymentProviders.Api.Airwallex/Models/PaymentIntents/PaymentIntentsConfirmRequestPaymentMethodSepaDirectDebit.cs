using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>SEPA Direct Debit information.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodSepaDirectDebit
{
    /// <summary>Account holder's address.</summary>
    [JsonProperty("address")]
    public PaymentIntentsConfirmRequestPaymentMethodSepaDirectDebitAddress? Address { get; set; }

    /// <summary>Bank of the account. Required when verification method is <c>truelayer</c>. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Indicate whether the account is a business account. Default to <c>false</c>.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The 2-letter ISO country/region code of the bank account. Required when verification method is <c>truelayer</c>. One of <c>GB</c>, <c>AT</c>, <c>BE</c>, <c>DE</c>, <c>ES</c>, <c>FI</c>, <c>FR</c>, <c>IE</c>, <c>IT</c>, <c>LT</c>, <c>NL</c>, <c>PL</c>, <c>PT</c>, <c>SE</c>.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>IBAN of the bank account. Required when verification method is <c>micro_deposit</c>. Should not be set when verification method is <c>truelayer</c>.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>The version of mandate language. Custom mandate version if you render your own mandate document to the payer instead of the default version provided by Airwallex.</summary>
    [JsonProperty("mandate_version")]
    public string? MandateVersion { get; set; }

    /// <summary>Email of the account holder. Required when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Name of the account holder. Required when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }

    /// <summary>Verification method. Can be <c>truelayer</c> or <c>micro_deposit</c>. Default: <c>micro_deposit</c>.</summary>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }
}

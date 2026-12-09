using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>BACS Direct Debit information.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodBacsDirectDebit
{
    /// <summary>Required when verification method is <c>micro_deposit</c>. Should not be set when verification method is <c>truelayer</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Account holder's address. Required when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("address")]
    public PaymentIntentsConfirmRequestPaymentMethodBacsDirectDebitAddress? Address { get; set; }

    /// <summary>Bank of the account. Required when verification method is <c>truelayer</c>. Should not be set when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Indicate whether the account is a business account. Default to <c>false</c>.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The version of mandate language. Custom mandate version if you render your own mandate document to the payer instead of the default version provided by Airwallex.</summary>
    [JsonProperty("mandate_version")]
    public string? MandateVersion { get; set; }

    /// <summary>Email of the account holder. Required when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Name of the account holder. Required when verification method is <c>micro_deposit</c>.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }

    /// <summary>6-digit number to identify a bank in the UK. Required when verification method is <c>micro_deposit</c>. Should not be set when verification method is <c>truelayer</c>.</summary>
    [JsonProperty("sort_code")]
    public string? SortCode { get; set; }

    /// <summary>Verification method. Can be <c>truelayer</c> or <c>micro_deposit</c>. Default: <c>micro_deposit</c>.</summary>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }
}

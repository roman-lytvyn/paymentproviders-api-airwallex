using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>EFT Direct Debit information.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodEftDirectDebit
{
    /// <summary>4-17 digits number to identify a bank account in Canada. Required when verification method is <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>. Should not be set when verification method is <c>plaid</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Indicate whether the account is a business account. Default to <c>false</c>.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>3-digit number to identify a institution in Canada. Required when verification method is <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>.Should not be set when verification method is <c>plaid</c>.</summary>
    [JsonProperty("institution_number")]
    public string? InstitutionNumber { get; set; }

    /// <summary>The version of mandate language. Custom mandate version if you render your own mandate document to the payer instead of the default version provided by Airwallex.</summary>
    [JsonProperty("mandate_version")]
    public string? MandateVersion { get; set; }

    /// <summary>Account holder's email. Required when verification method is <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Account holder name. Required when verification method is <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }

    /// <summary>5-digit number to identify a bank in Canada. Required when verification method is <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>. Should not be set when verification method is <c>plaid</c>.</summary>
    [JsonProperty("transit_number")]
    public string? TransitNumber { get; set; }

    /// <summary>Verification method. Can be <c>micro_deposit</c> or <c>micro_deposit_and_debit</c>. Default: <c>micro_deposit</c>.</summary>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }
}

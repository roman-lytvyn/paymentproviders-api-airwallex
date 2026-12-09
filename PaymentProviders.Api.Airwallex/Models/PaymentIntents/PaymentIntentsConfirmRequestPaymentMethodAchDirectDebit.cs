using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>ACH Direct Debit information.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodAchDirectDebit
{
    /// <summary>9-digit number to identify a bank in the US. Required when verification method is <c>micro_deposit</c>. Should not be set when verification method is <c>plaid</c>.</summary>
    [JsonProperty("aba_routing_number")]
    public string? AbaRoutingNumber { get; set; }

    /// <summary>4-17 digits number to identify a bank account in the US. Required when verification method is <c>micro_deposit</c>. Should not be set when verification method is <c>plaid</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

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

    /// <summary>Verification method. Can be <c>plaid</c> or <c>micro_deposit</c>. Default: <c>micro_deposit</c>.</summary>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }
}

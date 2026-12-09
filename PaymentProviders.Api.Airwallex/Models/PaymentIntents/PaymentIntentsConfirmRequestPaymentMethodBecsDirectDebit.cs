using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>BECS Direct Debit information. This must be provided if <c>type</c> is set to <c>becs_direct_debit</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodBecsDirectDebit
{
    /// <summary>4-9 digits number to identify a bank account in Australia.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>6-digit Bank-State-Branch number.</summary>
    [JsonProperty("bsb_number")]
    public string? BsbNumber { get; set; }

    /// <summary>Indicate whether the account is a business account. Default to <c>false</c>.</summary>
    [JsonProperty("business_account")]
    public bool? BusinessAccount { get; set; }

    /// <summary>The version of mandate language. Custom mandate version if you render your own mandate document to the payer instead of the default version provided by Airwallex.</summary>
    [JsonProperty("mandate_version")]
    public string? MandateVersion { get; set; }

    /// <summary>Account holder's email.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Account holder name.</summary>
    [JsonProperty("owner_name")]
    public string? OwnerName { get; set; }
}

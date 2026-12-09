using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoiceBankTransferInstructions
{
    /// <summary>Currency of the receiving account (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Name of the account holder receiving the transfer.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Category of the receiving bank account. One of <c>CHECKING</c>, <c>SAVINGS</c>, or <c>BUSINESS</c>.</summary>
    /// <seealso cref="InvoiceBankTransferInstructionsAccountCategory"/>
    [JsonProperty("account_category")]
    public string? AccountCategory { get; set; }

    /// <summary>Name of the financial institution in which the receiving account is domiciled.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>IBAN number.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Bank SWIFT or BIC code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }

    /// <summary>Bank routing number. Applicable only to accounts in the United States.</summary>
    [JsonProperty("routing_number")]
    public string? RoutingNumber { get; set; }

    /// <summary>Bank sort code. Applicable only to accounts in the United Kingdom.</summary>
    [JsonProperty("sort_code")]
    public string? SortCode { get; set; }

    /// <summary>Bank State Branch (BSB) number. Applicable only to accounts in Australia.</summary>
    [JsonProperty("bsb_number")]
    public string? BsbNumber { get; set; }

    /// <summary>Code identifying the bank. Applicable in markets including Singapore and Hong Kong.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Code identifying the bank branch. Used together with <c>bank_code</c>.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>Bank transit number. Applicable only to accounts in Canada.</summary>
    [JsonProperty("transit_number")]
    public string? TransitNumber { get; set; }

    /// <summary>Institution number identifying the bank. Applicable only to accounts in Canada.</summary>
    [JsonProperty("institution_number")]
    public string? InstitutionNumber { get; set; }

    /// <summary>Indicates who bears the bank charges on the transfer. Returned only for international (SWIFT) transfers. Omitted for local transfers. Possible value: - <c>OUR</c>: The payer covers all transfer charges so the full amount is received.</summary>
    [JsonProperty("charge_type")]
    public string? ChargeType { get; set; }

    /// <summary>The recipient's registered business address, used when making an international (SWIFT) transfer. Returned only for SWIFT transfers. Omitted for local transfers.</summary>
    [JsonProperty("merchant_address")]
    public InvoiceBankTransferInstructionsMerchantAddress? MerchantAddress { get; set; }

    /// <summary>Unique payment reference to include with the bank transfer to match the payment to this Invoice. Available after the Invoice is finalized.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}

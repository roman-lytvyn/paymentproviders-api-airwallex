using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class DepositDtoV2
{
    /// <summary>The amount of this deposit.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The date time in ISO8601 format when this deposit was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The <c>currency</c> (3-letter ISO-4217 code) of this deposit.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Estimated settlement time of this deposit. With ISO8601 format.</summary>
    [JsonProperty("estimated_settled_at")]
    public string? EstimatedSettledAt { get; set; }

    /// <summary>Empty unless the deposit is in a failure status (<c>REJECTED</c>, <c>REVERSED</c>).</summary>
    [JsonProperty("failure_details")]
    public CoreResourcesFailureDetails? FailureDetails { get; set; }

    /// <summary>Deposit fee.</summary>
    [JsonProperty("fee")]
    public DepositFee? Fee { get; set; }

    /// <summary>Funding Source unique identifier of this deposit. Applies to <c>DIRECT_DEBIT</c> deposit type. This is the same as your Linked Account unique identifier.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>Global Account unique identifier of this deposit. Applies to <c>BANK_TRANSFER</c> deposit type. Nullable for deposits via DBS_HK GA.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>A unique identifier of this deposit.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The payer of this transfer deposit.</summary>
    [JsonProperty("payer")]
    public DepositPayer? Payer { get; set; }

    /// <summary>The unique identifier on this deposit provided by the banking provider. Duplicates may occur in edge cases.</summary>
    [JsonProperty("provider_transaction_id")]
    public string? ProviderTransactionId { get; set; }

    /// <summary>A user specific reference that will be displayed to the bank account owner on the bank statement.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Actual settlement time of this deposit. With ISO8601 format.</summary>
    [JsonProperty("settled_at")]
    public string? SettledAt { get; set; }

    /// <summary>Status of this deposit.</summary>
    /// <seealso cref="DepositDtoV2Status"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Type of this deposit.</summary>
    /// <seealso cref="DepositDtoV2Type"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

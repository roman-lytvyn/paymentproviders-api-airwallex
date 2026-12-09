using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationTransfer
{
    /// <summary>The total amount (in transfer <c>transfer_currency</c>) the beneficiary receives for this transfer, and is governed by value specified in <c>fee_paid_by</c>, i.e. if <c>fee_paid_by</c> is <c>PAYER</c>, then the beneficiary receives the exact same <c>transfer_amount</c> since payer is responsible for the transfer fee. Otherwise, beneficiary receives <c>transfer_amount - fee</c> as the fee is implicitly passed onto the beneficiary.</summary>
    [JsonProperty("amount_beneficiary_receives")]
    public decimal? AmountBeneficiaryReceives { get; set; }

    /// <summary>The total amount (in <c>source_currency</c>) the payer has to pay for making this transfer. For example, if <c>fee_paid_by</c> is <c>PAYER</c> and FX conversion is not involved, then this is the sum of <c>transfer_amount + fee</c> as the payer is responsible for the fee. Otherwise this field is the same as <c>transfer_amount</c>.</summary>
    [JsonProperty("amount_payer_pays")]
    public decimal? AmountPayerPays { get; set; }

    /// <summary>The application fee options applied to this transfer.</summary>
    [JsonProperty("application_fee_options")]
    public List<SimulationApplicationFeeOption>? ApplicationFeeOptions { get; set; }

    /// <summary>Application fees in this transfer.</summary>
    [JsonProperty("application_fees")]
    public List<SimulationApplicationFee>? ApplicationFees { get; set; }

    /// <summary>Unique identifier of the batch containing the transfer.</summary>
    [JsonProperty("batch_transfer_id")]
    public string? BatchTransferId { get; set; }

    /// <summary>Details of the beneficiary.</summary>
    [JsonProperty("beneficiary")]
    public SimulationBeneficiary? Beneficiary { get; set; }

    /// <summary>beneficiary_id of the beneficiary contact used to create this transfer.</summary>
    [JsonProperty("beneficiary_id")]
    public string? BeneficiaryId { get; set; }

    /// <summary>Conversion details of a transfer with currency conversions.</summary>
    [JsonProperty("conversion")]
    public SimulationUnderlyingConversion? Conversion { get; set; }

    /// <summary>The time this transfer request was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Actual payout dispatch date. Payouts are dispatched at this date in actual processing. This date could be later than the transfer date.</summary>
    [JsonProperty("dispatch_date")]
    public string? DispatchDate { get; set; }

    /// <summary>Additional details populated after the transaction is sent to Airwallex's downstream for processing. Only available for some transfer methods - see Product Docs for details.</summary>
    [JsonProperty("dispatch_info")]
    public SimulationDispatchInfo? DispatchInfo { get; set; }

    /// <summary>Empty unless the transfer is in an error state.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>Empty unless the transfer is in an error state.</summary>
    [JsonProperty("failure_type")]
    public string? FailureType { get; set; }

    /// <summary>The transfer fee (in <c>source_currency</c>) for sending this transfer.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>The transfer fee currency. This should always equal to the <c>source_currency</c>.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("fee_currency")]
    public string? FeeCurrency { get; set; }

    /// <summary>Denotes whether <c>PAYER</c> / <c>BENEFICIARY</c> will be liable for the the transfer fee. Defaults to <c>PAYER</c> unless field is populated in the request.</summary>
    [JsonProperty("fee_paid_by")]
    public string? FeePaidBy { get; set; }

    /// <summary>The funding information of this transfer.</summary>
    [JsonProperty("funding")]
    public SimulationFunding? Funding { get; set; }

    /// <summary>Returned <c>id</c> that can be used to query the status of the transfer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Denotes whether to lock the conversion rate for a scheduled transfer with value <c>TRUE</c> or <c>FALSE</c>.This field should only be specified when a conversion is involved. If not specified, the default value is <c>TRUE</c>.</summary>
    [JsonProperty("lock_rate_on_create")]
    public bool? LockRateOnCreate { get; set; }

    /// <summary>A set of key-value pairs for storing your own data together with the transfer.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Details of the payer.</summary>
    [JsonProperty("payer")]
    public SimulationPayer? Payer { get; set; }

    /// <summary>payer_id of the payer contact used to create this transfer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }

    /// <summary>Prepayment details for a schedule transfer with currency conversions at a confirmed rate.</summary>
    [JsonProperty("prepayment")]
    public SimulationPrepayment? Prepayment { get; set; }

    /// <summary>Reason for the transfer instruction.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Bank transfer reference to be shown on beneficiary's bank transaction history.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Additional information about this transfer, which will not be passed to the beneficiary.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    /// <summary>A unique request identifier specified in the transfer request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Short transfer reference for support purposes.</summary>
    [JsonProperty("short_reference_id")]
    public string? ShortReferenceId { get; set; }

    /// <summary>Amount to be received.</summary>
    [JsonProperty("source_amount")]
    public decimal? SourceAmount { get; set; }

    /// <summary>Copied from the request if specified.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>The transfer status. Please see details in Transfer Statuses.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>(For SWIFT transfers only), specify who should bear SWIFT charges, either <c>SHARED</c> (default) or <c>PAYER</c>.</summary>
    [JsonProperty("swift_charge_option")]
    public string? SwiftChargeOption { get; set; }

    /// <summary>Amount to be paid.</summary>
    [JsonProperty("transfer_amount")]
    public decimal? TransferAmount { get; set; }

    /// <summary>Currency the transfer should be made in (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transfer_currency")]
    public string? TransferCurrency { get; set; }

    /// <summary>Date when transfer should be made (Copied from the request if specified).</summary>
    [JsonProperty("transfer_date")]
    public string? TransferDate { get; set; }

    /// <summary>Copied from the request if specified. Otherwise the system will populate this field automatically.</summary>
    [JsonProperty("transfer_method")]
    public string? TransferMethod { get; set; }

    /// <summary>The time this transfer request was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

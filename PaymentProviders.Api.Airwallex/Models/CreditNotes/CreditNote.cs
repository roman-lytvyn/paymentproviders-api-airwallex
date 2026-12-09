using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNote
{
    /// <summary>Amount credited to decrease the amount of an unpaid invoice.</summary>
    [JsonProperty("adjustment_amount")]
    public decimal? AdjustmentAmount { get; set; }

    /// <summary>ID of the Billing Customer.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Time when this credit note was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the credit note (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>An explanation for issuing the credit note when the reason enum is set to <c>OTHER</c>. This field is required if the reason is <c>OTHER</c> and must be omitted or <c>null</c> for all other reason values.</summary>
    [JsonProperty("custom_reason")]
    public string? CustomReason { get; set; }

    /// <summary>The ID of the E-Invoicing Document associated with this Credit Note. <c>null</c> when no E-Invoicing Document has been created.</summary>
    [JsonProperty("e_invoicing_document_id")]
    public string? EInvoicingDocumentId { get; set; }

    /// <summary>Time at which the credit note was finalized.</summary>
    [JsonProperty("finalized_at")]
    public string? FinalizedAt { get; set; }

    /// <summary>ID of the Credit Note object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ID of the Invoice.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>Customer-facing text that appears on the credit note PDF.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A unique number that identifies this particular credit note and appears on the PDF of the credit note and its associated invoice.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Amount credited outside of Airwallex.</summary>
    [JsonProperty("out_of_band_amount")]
    public decimal? OutOfBandAmount { get; set; }

    /// <summary>The link to download the PDF for the credit note. The URL will be valid for 35 days. If the credit note has not been finalized yet, this will be <c>null</c>.</summary>
    [JsonProperty("pdf_url")]
    public string? PdfUrl { get; set; }

    /// <summary>Reason for issuing this credit note, one of: <c>PRODUCT_RETURN</c>, <c>ORDER_CHANGE</c>, <c>PRODUCT_OR_SERVICE_UNSATISFACTORY</c>, <c>BILLING_ERROR</c>, <c>GOODWILL_GESTURE</c>, <c>OTHER</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Amount credited with refund.</summary>
    [JsonProperty("refund_amount")]
    public decimal? RefundAmount { get; set; }

    /// <summary>Status of the refund, one of <c>CREATED</c>, <c>SUCCEEDED</c> or <c>FAILED</c>. If no refund was created by this Credit Note, the status will be <c>null</c>.</summary>
    [JsonProperty("refund_status")]
    public string? RefundStatus { get; set; }

    /// <summary>Status of the credit note, one of <c>DRAFT</c>, <c>FINALIZED</c>, and <c>VOIDED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The total amount of the credit note, including tax.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The aggregate amounts calculated per discount across all credit note line items and the credit note.</summary>
    [JsonProperty("total_discount_amounts")]
    public List<DiscountAmount>? TotalDiscountAmounts { get; set; }

    /// <summary>The aggregate amounts calculated per tax rate for all line items.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>The type of the credit note, one of: <c>BEFORE_PAYMENT</c>, <c>AFTER_PAYMENT</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Time when this credit note was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Time at which the credit note was voided.</summary>
    [JsonProperty("voided_at")]
    public string? VoidedAt { get; set; }
}

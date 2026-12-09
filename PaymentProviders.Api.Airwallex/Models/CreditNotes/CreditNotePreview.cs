using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNotePreview
{
    /// <summary>Amount credited to decrease the amount of an unpaid invoice.</summary>
    [JsonProperty("adjustment_amount")]
    public decimal? AdjustmentAmount { get; set; }

    /// <summary>ID of the Billing Customer.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>The currency of the credit note (in 3-letter ISO-4217 format).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>An explanation for issuing the credit note when the reason enum is set to <c>OTHER</c>. This field is required if the reason is <c>OTHER</c> and must be omitted or <c>null</c> for all other reason values.</summary>
    [JsonProperty("custom_reason")]
    public string? CustomReason { get; set; }

    /// <summary>ID of the Invoice.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The list of credit note line items in the preview.</summary>
    [JsonProperty("line_items")]
    public List<CreditNoteLineItemPreview>? LineItems { get; set; }

    /// <summary>Customer-facing text that appears on the credit note PDF.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Reason for issuing this credit note, one of: <c>PRODUCT_RETURN</c>, <c>ORDER_CHANGE</c>, <c>PRODUCT_OR_SERVICE_UNSATISFACTORY</c>, <c>BILLING_ERROR</c>, <c>GOODWILL_GESTURE</c>, <c>OTHER</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Amount credited with refund.</summary>
    [JsonProperty("refund_amount")]
    public decimal? RefundAmount { get; set; }

    /// <summary>The total amount of the credit note, including tax.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The aggregate amounts calculated per discount across all credit note line items and the credit note.</summary>
    [JsonProperty("total_discount_amounts")]
    public List<DiscountAmount>? TotalDiscountAmounts { get; set; }

    /// <summary>The total tax amount of the credit note.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>The type of the credit note, one of: <c>BEFORE_PAYMENT</c>, <c>AFTER_PAYMENT</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

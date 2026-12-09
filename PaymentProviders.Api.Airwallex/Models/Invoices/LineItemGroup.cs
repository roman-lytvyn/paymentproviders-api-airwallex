using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LineItemGroup
{
    /// <summary>The id of the line item group.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ID of the Invoice object that this Invoice Line Item Group belongs to.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>Describes what this line item group charges for.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>The end of the billing period associated with this Invoice Line Item Group. This value is exclusive.</summary>
    [JsonProperty("period_ends_at")]
    public string? PeriodEndsAt { get; set; }

    /// <summary>The start of the billing period associated with this Invoice Line Item Group. This value is inclusive.</summary>
    [JsonProperty("period_starts_at")]
    public string? PeriodStartsAt { get; set; }

    /// <summary>Total amount of all line items in this group.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>Total discount amount of all line items in this group.</summary>
    [JsonProperty("total_discount_amount")]
    public decimal? TotalDiscountAmount { get; set; }

    /// <summary>Total quantity across all line items in this group.</summary>
    [JsonProperty("total_quantity")]
    public decimal? TotalQuantity { get; set; }

    /// <summary>Total amount available for future credits in this group.</summary>
    [JsonProperty("total_remaining_creditable_amount")]
    public decimal? TotalRemainingCreditableAmount { get; set; }

    /// <summary>Total quantity available for future credits in this group.</summary>
    [JsonProperty("total_remaining_creditable_quantity")]
    public decimal? TotalRemainingCreditableQuantity { get; set; }

    /// <summary>Total tax amount of all line items in this group.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }
}

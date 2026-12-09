using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNoteLineItem
{
    /// <summary>The amount of the Credit Note Line Item.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Time when the Credit Note Line Item was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ID of the Credit Note that this Credit Note Line Item belongs to.</summary>
    [JsonProperty("credit_note_id")]
    public string? CreditNoteId { get; set; }

    /// <summary>The currency of the Credit Note Line Item in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Description of the Credit Note Line Item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The amount of discount calculated per discount for this credit note line item. The Discount applied to the credit note will be apportioned to the discount_amounts of each credit note line item.</summary>
    [JsonProperty("discount_amounts")]
    public List<DiscountAmount>? DiscountAmounts { get; set; }

    /// <summary>ID of the Credit Note Line Item object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ID of the Invoice Line Item that this credit note line item references.</summary>
    [JsonProperty("invoice_line_item_id")]
    public string? InvoiceLineItemId { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The price tier this line item belongs to. Only present for graduated or volume pricing.</summary>
    [JsonProperty("price_tier")]
    public InvoiceItemPriceTier? PriceTier { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The tax amount of this line item.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>The tax breakdown details the exact taxes that apply to this line item.</summary>
    [JsonProperty("tax_breakdown")]
    public List<TaxBreakdownItem>? TaxBreakdown { get; set; }

    /// <summary>The effective tax percent applied to this line item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>The unit amount of the Credit Note Line Item.</summary>
    [JsonProperty("unit_amount")]
    public decimal? UnitAmount { get; set; }

    /// <summary>Time when the Credit Note Line Item was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoiceItem
{
    /// <summary>The amount of the Invoice Line Item.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>List of discounts that are applied to the invoice. Discounts of invoice line items are applied before invoice discounts.</summary>
    [JsonProperty("applied_discounts")]
    public List<DiscountResponse>? AppliedDiscounts { get; set; }

    /// <summary>Time when the price was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the Invoice Line Item in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Description of the Invoice Line Item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The amount of discount calculated per discount for this line item. The Discount applied to the invoice will be apportioned to the DiscountAmountResponses of each invoice line item.</summary>
    [JsonProperty("discount_amounts")]
    public List<DiscountAmount>? DiscountAmounts { get; set; }

    /// <summary>ID of the Invoice Line Item object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ID of the Invoice object that this Invoice Line Item belongs to.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>String to describe what this line item charges for.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>The ID of the line item group this line item belongs to.</summary>
    [JsonProperty("line_item_group_id")]
    public string? LineItemGroupId { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The end of the billing period associated with this Invoice Line Item. This value is exclusive.</summary>
    [JsonProperty("period_ends_at")]
    public string? PeriodEndsAt { get; set; }

    /// <summary>The start of the billing period associated with this Invoice Line Item. This value is inclusive.</summary>
    [JsonProperty("period_starts_at")]
    public string? PeriodStartsAt { get; set; }

    /// <summary>Price subscribed by the customer. Mutually exclusive with <c>rate_card_item</c>.</summary>
    [JsonProperty("price")]
    public PriceWithProduct? Price { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>The price tier this line item belongs to. Only present for graduated or volume pricing. Mutually exclusive with <c>rate_card_item_tier</c>.</summary>
    [JsonProperty("price_tier")]
    public InvoiceItemPriceTier? PriceTier { get; set; }

    /// <summary>Rate Card Item billed to the customer. Mutually exclusive with <c>price</c>.</summary>
    [JsonProperty("rate_card_item")]
    public RateCardItem? RateCardItem { get; set; }

    /// <summary>The Rate Card Item tier this line item belongs to. Only present for graduated or volume pricing. Mutually exclusive with <c>price_tier</c>.</summary>
    [JsonProperty("rate_card_item_tier")]
    public InvoiceItemPriceTier? RateCardItemTier { get; set; }

    /// <summary>The total amount currently available to be credited for this invoice line item, excluding tax and discount.</summary>
    [JsonProperty("remaining_creditable_amount")]
    public decimal? RemainingCreditableAmount { get; set; }

    /// <summary>Defines the maximum quantity of this line item available for future credits.</summary>
    [JsonProperty("remaining_creditable_quantity")]
    public decimal? RemainingCreditableQuantity { get; set; }

    /// <summary>The tax amount for this line item.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>The tax breakdown details the exact taxes that apply to this line item.</summary>
    [JsonProperty("tax_breakdown")]
    public List<TaxBreakdownItem>? TaxBreakdown { get; set; }

    /// <summary>The effective tax percent of this invoice line item.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>Time when the price was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

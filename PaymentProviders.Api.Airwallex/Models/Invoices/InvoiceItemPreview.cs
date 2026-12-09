using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoiceItemPreview
{
    /// <summary>The amount of the Invoice Line Item.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>List of discounts that are applied to the invoice. Discounts of invoice line items are applied before invoice discounts.</summary>
    [JsonProperty("applied_discounts")]
    public List<DiscountResponse>? AppliedDiscounts { get; set; }

    /// <summary>The currency of the Invoice Line Item in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The amount of discount calculated per discount for this line item. The Discount applied to the invoice will be apportioned to the DiscountAmountResponses of each invoice line item.</summary>
    [JsonProperty("discount_amounts")]
    public List<DiscountAmount>? DiscountAmounts { get; set; }

    /// <summary>The end of the billing period associated with this Invoice Line Item. This value is exclusive.</summary>
    [JsonProperty("period_ends_at")]
    public string? PeriodEndsAt { get; set; }

    /// <summary>The start of the billing period associated with this Invoice Line Item. This value is inclusive.</summary>
    [JsonProperty("period_starts_at")]
    public string? PeriodStartsAt { get; set; }

    /// <summary>Price subscribed by the customer.</summary>
    [JsonProperty("price")]
    public Price? Price { get; set; }

    /// <summary>The product quantity.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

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
}

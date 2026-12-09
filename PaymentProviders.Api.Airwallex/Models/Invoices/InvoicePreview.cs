using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicePreview
{
    /// <summary>List of discounts that are applied to the invoice. Discounts of invoice line items are applied before invoice discounts.</summary>
    [JsonProperty("applied_discounts")]
    public List<DiscountResponse>? AppliedDiscounts { get; set; }

    /// <summary>The automatic tax status of this invoice.</summary>
    /// <seealso cref="AutomaticTaxStatus"/>
    [JsonProperty("automatic_tax_status")]
    public string? AutomaticTaxStatus { get; set; }

    /// <summary>ID of the Billing Customer who will be charged.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Time when this invoice will be created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the Invoice in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The tax percent between <c>0</c> and <c>100</c> to be applied to each Line Item's price. The tax will be exclusive. Defaults to <c>0</c>.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>Whether automatic tax is enabled for this invoice. When enabled, the system attempts to calculate taxes automatically.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>The preview invoice items.</summary>
    [JsonProperty("items")]
    public List<InvoiceItemPreview>? Items { get; set; }

    /// <summary>ID of the legal entity to be used for the Invoice as billing entity.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>ID of the Subscription which generated this invoice, if any.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The total amount of the invoice.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The aggregate amounts calculated per discount across all Invoice Line Items and the Invoice.</summary>
    [JsonProperty("total_discount_amounts")]
    public List<DiscountAmount>? TotalDiscountAmounts { get; set; }

    /// <summary>The aggregate amounts calculated for all line items.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }
}

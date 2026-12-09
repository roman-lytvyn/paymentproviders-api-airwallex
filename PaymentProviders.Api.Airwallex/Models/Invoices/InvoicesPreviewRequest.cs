using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesPreviewRequest
{
    /// <summary>ID of the Billing Customer to invoice. Required and only applicable when <c>subscription_id</c> is not provided.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>A future timestamp in the first billing cycle used to align subsequent billing dates. Only applicable when <c>subscription_id</c> is not provided.</summary>
    [JsonProperty("billing_cycle_anchor_at")]
    public string? BillingCycleAnchorAt { get; set; }

    /// <summary>Exclusive tax percentage applied to invoice line items, from <c>0</c> to <c>100</c>. Defaults to <c>0</c> for a new subscription.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>Discounts applied to the invoice after line item discounts. Supports one discount. When <c>subscription_id</c> is provided, replaces subscription discounts; an empty list removes them.</summary>
    [JsonProperty("discounts")]
    public List<InvoicesPreviewRequestDiscountsItem>? Discounts { get; set; }

    /// <summary>Whether to calculate invoice taxes automatically. Defaults to <c>false</c> for a new subscription.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>The subscription end time.</summary>
    [JsonProperty("ends_at")]
    public string? EndsAt { get; set; }

    /// <summary>List of Subscription Items used to preview the invoice. Required when <c>subscription_id</c> is not provided. When <c>subscription_id</c> is provided, previews adding, updating, or deleting items when the list is not empty.</summary>
    [JsonProperty("items")]
    public List<InvoicesPreviewRequestItemsItem>? Items { get; set; }

    /// <summary>ID of the legal entity used as the billing entity. Available in the response of Retrieve account details.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>The subscription start time. Defaults to starting immediately for a new subscription. When <c>subscription_id</c> is provided, only applicable to <c>PENDING</c> subscriptions.</summary>
    [JsonProperty("starts_at")]
    public string? StartsAt { get; set; }

    /// <summary>ID of the Subscription to preview. With update parameters, previews the update result; otherwise previews the upcoming invoice. If omitted, previews a new subscription's first invoice.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The trial end time. Use <c>NOW</c> to end the trial immediately.</summary>
    [JsonProperty("trial_ends_at")]
    public string? TrialEndsAt { get; set; }

    /// <summary>Billing behavior to preview. Only applicable when <c>subscription_id</c> is provided. Defaults to <c>DEFER_CHARGE_AND_KEEP_CYCLE</c>.</summary>
    /// <seealso cref="InvoicesPreviewRequestBillingAction"/>
    [JsonProperty("billing_action")]
    public string? BillingAction { get; set; }

    /// <summary>Default proration treatment for Subscription Item changes. Only applicable when <c>subscription_id</c> is provided. Defaults to <c>PRORATED</c>.</summary>
    /// <seealso cref="InvoicesPreviewRequestDefaultProrationMode"/>
    [JsonProperty("default_proration_mode")]
    public string? DefaultProrationMode { get; set; }

    /// <summary>Timestamp used to calculate prorations. Only applicable when <c>subscription_id</c> is provided. Must fall within the current billing period. Use the same value in Update a Subscription for consistent proration timing.</summary>
    [JsonProperty("proration_date")]
    public string? ProrationDate { get; set; }
}

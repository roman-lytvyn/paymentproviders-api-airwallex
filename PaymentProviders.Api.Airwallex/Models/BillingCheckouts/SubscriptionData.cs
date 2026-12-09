using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The settings of subscription to be passed to the subscription creation upon completion of the Billing Checkout in <c>SUBSCRIPTION</c> mode.</summary>
public class SubscriptionData
{
    /// <summary>Number of days from invoice finalization until payment is due. Defaults to <c>0</c>.</summary>
    [JsonProperty("days_until_due")]
    public long? DaysUntilDue { get; set; }

    /// <summary>Invoices for the Subscription will be created using the specified settings.</summary>
    [JsonProperty("default_invoice_template")]
    public SubscriptionDefaultInvoiceTemplate? DefaultInvoiceTemplate { get; set; }

    /// <summary>The tax rate between 0 and 100(%) to be applied to invoices to be generated. The tax will be exclusive. Defaults to 0.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>The total duration of the subscription.</summary>
    [JsonProperty("duration")]
    public SubscriptionDuration? Duration { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The billing cycle for recurring charges.</summary>
    [JsonProperty("recurring")]
    public SubscriptionRecurring? Recurring { get; set; }

    /// <summary>Time when the subscription started or scheduled to start. Defaults to start immediately after creation.</summary>
    [JsonProperty("starts_at")]
    public string? StartsAt { get; set; }

    /// <summary>The end time of the trial if applicable.</summary>
    [JsonProperty("trial_ends_at")]
    public string? TrialEndsAt { get; set; }
}

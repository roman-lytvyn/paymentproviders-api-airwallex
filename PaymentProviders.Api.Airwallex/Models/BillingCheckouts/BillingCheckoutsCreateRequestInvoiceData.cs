using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The settings of invoice to be passed to the invoice creation upon completion of the Billing Checkout in <c>PAYMENT</c> mode.</summary>
public class BillingCheckoutsCreateRequestInvoiceData
{
    /// <summary>Number of days from invoice finalization until payment is due.</summary>
    [JsonProperty("days_until_due")]
    public long? DaysUntilDue { get; set; }

    /// <summary>The tax rate between 0 and 100(%) to be applied to invoices to be generated. The tax will be exclusive. Defaults to 0.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>Due date set by the merchant for this invoice, if any. Only one of <c>days_until_due</c> and <c>due_at</c> should be passed.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }

    /// <summary>String used for merchants to share a custom message to their customers. Referenced as memo or invoice note in Webapp.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
}

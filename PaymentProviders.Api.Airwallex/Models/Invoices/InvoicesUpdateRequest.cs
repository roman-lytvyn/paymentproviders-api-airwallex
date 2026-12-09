using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoicesUpdateRequest
{
    /// <summary>ID of the Billing Customer who this Invoice is to be issued to.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Specify how payment is collected, one of <c>AUTO_CHARGE</c>, <c>CHARGE_ON_CHECKOUT</c> or <c>OUT_OF_BAND</c>.</summary>
    [JsonProperty("collection_method")]
    public string? CollectionMethod { get; set; }

    /// <summary>The currency of the Invoice in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Number of days from invoice finalization until payment is due. Only one of <c>days_until_due</c> and <c>due_at</c> should be passed.</summary>
    [JsonProperty("days_until_due")]
    public long? DaysUntilDue { get; set; }

    /// <summary>The tax percent between <c>0</c> and <c>100</c> to be applied to each Line Item's price. The tax will be exclusive.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>Desired set of invoice-level discounts. If provided, replaces all existing discounts. Currently, only one element is supported.</summary>
    [JsonProperty("discounts")]
    public List<InvoicesUpdateRequestDiscountsItem>? Discounts { get; set; }

    /// <summary>Due date set by the merchant for this invoice, if any. Only one of <c>days_until_due</c> and <c>due_at</c> should be passed.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }

    /// <summary>Whether automatic tax is enabled for this invoice. When enabled, the system attempts to calculate taxes automatically.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>Additional payment instructions or supplementary information that merchants can share with their customers. Displayed in the Invoice PDF.</summary>
    [JsonProperty("footer")]
    public string? Footer { get; set; }

    /// <summary>ID of the legal entity to be used as billing entity. You can find this ID in the Airwallex web app &gt; Settings.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section. Required if <c>collection_method</c> is <c>CHARGE_ON_CHECKOUT</c> when the invoice is finalized.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>String used to describe the object. Referenced as memo or invoice note in Webapp.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of key-value pairs that you can attach to an invoice object. It can be useful for storing additional information about the invoice in a structured format.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Payment settings of this Invoice. Only applicable if collection_method is <c>CHARGE_ON_CHECKOUT</c>.</summary>
    [JsonProperty("payment_options")]
    public InvoicesUpdateRequestPaymentOptions? PaymentOptions { get; set; }

    /// <summary>ID of the Payment Source to pay for the invoice. Required when <c>collection_method</c> is <c>AUTO_CHARGE</c>. If <c>collection_method</c> is <c>CHARGE_ON_CHECKOUT</c>, a Payment Source is automatically created during invoice payment when <c>payment_options.payment_method_save.next_triggered_by</c> is <c>MERCHANT</c> and <c>payment_options.payment_method_save.mode</c> is <c>ENABLED</c>, or when it is <c>COLLECT_CONSENT</c> and the customer has given consent.</summary>
    [JsonProperty("payment_source_id")]
    public string? PaymentSourceId { get; set; }

    /// <summary>UI configuration for the digital invoice page.</summary>
    [JsonProperty("ui_options")]
    public InvoicesUpdateRequestUiOptions? UiOptions { get; set; }
}

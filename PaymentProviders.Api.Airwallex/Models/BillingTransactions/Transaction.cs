using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Transaction
{
    /// <summary>The total amount of this billing transaction.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>ID of the Billing Customer who is making this Billing Transaction.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Time when this billing transaction was cancelled.</summary>
    [JsonProperty("cancelled_at")]
    public string? CancelledAt { get; set; }

    /// <summary>Time when this billing transaction was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the Billing Transaction in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>ID of the Payment Intent associated with the Billing Transaction when type is <c>PAYMENT</c>, or ID of the Refund when type is <c>REFUND</c>.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>ID of the Billing Transaction object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ID of the Invoice this billing transaction is associated with.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Returns true if the billing transaction was manually marked as succeeded, returns false if the transaction hasn't succeeded yet or was processed on Airwallex.</summary>
    [JsonProperty("out_of_band")]
    public bool? OutOfBand { get; set; }

    /// <summary>ID of the Payment Source for which this billing transaction is made.</summary>
    [JsonProperty("payment_source_id")]
    public string? PaymentSourceId { get; set; }

    /// <summary>Status of the billing transaction, one of <c>CREATED</c>, <c>SUCCEEDED</c>, <c>CANCELLED</c> and <c>FAILED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time that the billing transaction succeeded.</summary>
    [JsonProperty("succeeded_at")]
    public string? SucceededAt { get; set; }

    /// <summary>Type of the billing transaction. One of <c>PAYMENT</c> or <c>REFUND</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Time when this billing transaction was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>ID of the Credit Note this Billing Transaction is associated with.</summary>
    [JsonProperty("credit_note_id")]
    public string? CreditNoteId { get; set; }
}

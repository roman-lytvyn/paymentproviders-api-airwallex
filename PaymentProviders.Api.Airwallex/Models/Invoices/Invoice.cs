using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Invoice
{
    /// <summary>The total amount remaining to be paid on this invoice. When the amount due reaches 0, the invoice payment status transitions to <c>PAID</c>.</summary>
    [JsonProperty("amount_due")]
    public decimal? AmountDue { get; set; }

    /// <summary>List of discounts that are applied to the invoice. Discounts of invoice line items are applied before invoice discounts.</summary>
    [JsonProperty("applied_discounts")]
    public List<DiscountResponse>? AppliedDiscounts { get; set; }

    /// <summary>The automatic tax status of this invoice.</summary>
    /// <seealso cref="AutomaticTaxStatus"/>
    [JsonProperty("automatic_tax_status")]
    public string? AutomaticTaxStatus { get; set; }

    /// <summary>Bank transfer instructions for paying this Invoice. Included when bank transfer is enabled, the Invoice currency is supported, and the Billing Customer is eligible.</summary>
    [JsonProperty("bank_transfer_instructions")]
    public InvoiceBankTransferInstructions? BankTransferInstructions { get; set; }

    /// <summary>Snapshot of the Billing Customer captured on this invoice.</summary>
    [JsonProperty("billing_customer")]
    public BillingBillingCustomerSnapshot? BillingCustomer { get; set; }

    /// <summary>ID of the Billing Customer who this Invoice is issued to.</summary>
    [JsonProperty("billing_customer_id")]
    public string? BillingCustomerId { get; set; }

    /// <summary>Specify how payment is collected, one of <c>AUTO_CHARGE</c>, <c>CHARGE_ON_CHECKOUT</c> or <c>OUT_OF_BAND</c>.</summary>
    [JsonProperty("collection_method")]
    public string? CollectionMethod { get; set; }

    /// <summary>Time when this invoice was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The total amount of all credit notes issued for this invoice after invoice payment.</summary>
    [JsonProperty("credit_note_amount_after_payment")]
    public decimal? CreditNoteAmountAfterPayment { get; set; }

    /// <summary>The total amount of all credit notes issued for this invoice before invoice payment.</summary>
    [JsonProperty("credit_note_amount_before_payment")]
    public decimal? CreditNoteAmountBeforePayment { get; set; }

    /// <summary>The currency of the Invoice in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Number of days from invoice finalization until payment is due.</summary>
    [JsonProperty("days_until_due")]
    public long? DaysUntilDue { get; set; }

    /// <summary>The tax percent between <c>0</c> and <c>100</c> to be applied to each Line Item's price. The tax will be exclusive.</summary>
    [JsonProperty("default_tax_percent")]
    public decimal? DefaultTaxPercent { get; set; }

    /// <summary>Due date set by the merchant for this invoice, if any.</summary>
    [JsonProperty("due_at")]
    public string? DueAt { get; set; }

    /// <summary>The ID of the E-Invoicing Document associated with this Invoice. <c>null</c> when no E-Invoicing Document has been created.</summary>
    [JsonProperty("e_invoicing_document_id")]
    public string? EInvoicingDocumentId { get; set; }

    /// <summary>Whether automatic tax is enabled for this invoice. When enabled, the system attempts to calculate taxes automatically.</summary>
    [JsonProperty("enable_automatic_tax")]
    public bool? EnableAutomaticTax { get; set; }

    /// <summary>The time that the invoice draft was finalized.</summary>
    [JsonProperty("finalized_at")]
    public string? FinalizedAt { get; set; }

    /// <summary>Additional payment instructions or supplementary information that merchants can share with their customers. Displayed in the Invoice PDF.</summary>
    [JsonProperty("footer")]
    public string? Footer { get; set; }

    /// <summary>URL of the hosted page where customers can view and pay this invoice. The URL is valid for 35 days.</summary>
    [JsonProperty("hosted_url")]
    public string? HostedUrl { get; set; }

    /// <summary>ID of the Invoice object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Time of last payment attempt. Only applicable when <c>subscription_id</c> is not <c>null</c>.</summary>
    [JsonProperty("last_payment_attempt_at")]
    public string? LastPaymentAttemptAt { get; set; }

    /// <summary>ID of the legal entity to be used as billing entity. You can find this ID in the Airwallex web app &gt; Settings.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>ID of the linked payment account to collect payment. You can find this ID in the Airwallex web app &gt; Settings &gt; Account details, within the Account Information section.</summary>
    [JsonProperty("linked_payment_account_id")]
    public string? LinkedPaymentAccountId { get; set; }

    /// <summary>String used to describe the object. Referenced as memo or invoice note in Webapp.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>A set of string key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Time of next payment attempt. Only applicable when <c>subscription_id</c> is not <c>null</c>.</summary>
    [JsonProperty("next_payment_attempt_at")]
    public string? NextPaymentAttemptAt { get; set; }

    /// <summary>A unique, identifying string that appears on emails sent to the customer for this invoice.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The time that the invoice was paid.</summary>
    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    /// <summary>Returns <c>true</c> if the invoice was manually marked paid, returns <c>false</c> if the invoice hasn't been paid yet or was paid on Airwallex.</summary>
    [JsonProperty("paid_out_of_band")]
    public bool? PaidOutOfBand { get; set; }

    /// <summary>The number of payment attempts made on this invoice so far. Only applicable when <c>subscription_id</c> is not <c>null</c>.</summary>
    [JsonProperty("past_payment_attempt_count")]
    public long? PastPaymentAttemptCount { get; set; }

    /// <summary>Payment settings of this Invoice. Only applicable if collection_method is <c>CHARGE_ON_CHECKOUT</c>.</summary>
    [JsonProperty("payment_options")]
    public InvoicePaymentOptions? PaymentOptions { get; set; }

    /// <summary>ID of the Payment Source to pay for the invoice. If <c>collection_method</c> is <c>CHARGE_ON_CHECKOUT</c>, a Payment Source is automatically created during invoice payment when <c>payment_options.payment_method_save.next_triggered_by</c> is <c>MERCHANT</c> and <c>payment_options.payment_method_save.mode</c> is <c>ENABLED</c>, or when it is <c>COLLECT_CONSENT</c> and the customer has given consent.</summary>
    [JsonProperty("payment_source_id")]
    public string? PaymentSourceId { get; set; }

    /// <summary>Status of the payment for the invoice, one of <c>UNPAID</c> and <c>PAID</c>.</summary>
    [JsonProperty("payment_status")]
    public string? PaymentStatus { get; set; }

    /// <summary>The link to download the PDF for the invoice. The URL will be valid for 35 days. If the invoice has not been finalized yet, this will be <c>null</c>.</summary>
    [JsonProperty("pdf_url")]
    public string? PdfUrl { get; set; }

    /// <summary>The number of the remaining payment attempts. If <c>0</c>, no more payment attempts would be triggered automatically for this invoice. Only applicable when <c>subscription_id</c> is not <c>null</c>.</summary>
    [JsonProperty("remaining_payment_attempt_count")]
    public long? RemainingPaymentAttemptCount { get; set; }

    /// <summary>Status of the invoice. Once the invoice is created, it will be defaulted to <c>DRAFT</c>, and once the invoice is finalized, it will turn to <c>FINALIZED</c>. When an invoice is voided, it will become <c>VOIDED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>ID of the Subscription that generated this invoice, if any.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>UI configuration for the digital invoice page.</summary>
    [JsonProperty("ui_options")]
    public InvoiceUiOptions? UiOptions { get; set; }

    /// <summary>The total amount of the invoice, including tax and discount if applicable.</summary>
    [JsonProperty("total_amount")]
    public decimal? TotalAmount { get; set; }

    /// <summary>The aggregate amounts calculated per discount across all Invoice Line Items and the Invoice.</summary>
    [JsonProperty("total_discount_amounts")]
    public List<DiscountAmount>? TotalDiscountAmounts { get; set; }

    /// <summary>The aggregate amounts calculated for all line items.</summary>
    [JsonProperty("total_tax_amount")]
    public decimal? TotalTaxAmount { get; set; }

    /// <summary>Time when this invoice was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The time that the invoice was voided.</summary>
    [JsonProperty("voided_at")]
    public string? VoidedAt { get; set; }
}

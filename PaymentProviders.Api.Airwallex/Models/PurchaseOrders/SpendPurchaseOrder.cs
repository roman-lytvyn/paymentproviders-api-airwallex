using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase order representing a commitment to purchase goods or services from a vendor, including line items, billing details, contact information, and optional recurrence settings.</summary>
public class SpendPurchaseOrder
{
    /// <summary>Unique identifier of the purchase order.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the legal entity associated with the purchase order.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Unique identifier of the vendor associated with the purchase order.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Currency of the purchase order, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Tax-exclusive amount per occurrence for recurring purchase orders. This field is null for one-time purchase orders.</summary>
    [JsonProperty("recurring_amount")]
    public string? RecurringAmount { get; set; }

    /// <summary>Total tax-exclusive amount of this purchase order. For recurring purchase orders, this is the cumulative amount across all occurrences.</summary>
    [JsonProperty("total_amount")]
    public string? TotalAmount { get; set; }

    /// <summary>Total tax-exclusive amount already billed against this purchase order.</summary>
    [JsonProperty("billed_amount")]
    public string? BilledAmount { get; set; }

    /// <summary>Unique reference number for this purchase order.</summary>
    [JsonProperty("purchase_order_number")]
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>External identifier for this purchase order in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Purchase order status.</summary>
    /// <seealso cref="SpendPurchaseOrderStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Error message describing the sync failure reason, populated when the sync status is updated via the API. Null when no sync error has occurred.</summary>
    [JsonProperty("sync_error_message")]
    public string? SyncErrorMessage { get; set; }

    /// <summary>Defines the schedule and duration for a recurring purchase order.</summary>
    [JsonProperty("recurrence")]
    public Recurrence? Recurrence { get; set; }

    /// <summary>Description of the purchase order.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Additional note or instruction for the vendor regarding this purchase order.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Net payment terms in days.</summary>
    [JsonProperty("net_payment_terms_in_days")]
    public long? NetPaymentTermsInDays { get; set; }

    /// <summary>Expected delivery date for the goods or services, in ISO8601 format.</summary>
    [JsonProperty("promise_date")]
    public string? PromiseDate { get; set; }

    /// <summary>List of user emails who can approve the purchase order.</summary>
    [JsonProperty("approvers")]
    public List<string>? Approvers { get; set; }

    /// <summary>Email of the internal owner responsible for managing this purchase order.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Purchase Order Contact Information.</summary>
    [JsonProperty("contacts")]
    public PurchaseOrderContacts? Contacts { get; set; }

    /// <summary>List of file attachments associated with the purchase order.</summary>
    [JsonProperty("attachments")]
    public List<Attachment>? Attachments { get; set; }

    /// <summary>List of line items on the purchase order.</summary>
    [JsonProperty("line_items")]
    public List<PurchaseOrderLineItem>? LineItems { get; set; }

    /// <summary>List of comments on the purchase order.</summary>
    [JsonProperty("comments")]
    public List<Comment>? Comments { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

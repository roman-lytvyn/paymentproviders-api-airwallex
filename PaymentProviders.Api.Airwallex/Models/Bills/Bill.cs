using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bill representing an accounts payable obligation, including payment details, line items, and accounting categorization.</summary>
public class Bill
{
    /// <summary>Unique identifier of the bill.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the legal entity associated with the bill.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Invoice number associated with the bill.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Total amount of the bill.</summary>
    [JsonProperty("billing_amount")]
    public string? BillingAmount { get; set; }

    /// <summary>Currency of the bill, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Bill status.</summary>
    /// <seealso cref="BillStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Error message describing the sync failure reason, populated when the sync status is updated via the API. Null when no sync error has occurred.</summary>
    [JsonProperty("sync_error_message")]
    public string? SyncErrorMessage { get; set; }

    /// <summary>Tax status indicating whether amounts include or exclude tax.</summary>
    /// <seealso cref="BillTaxStatus"/>
    [JsonProperty("tax_status")]
    public string? TaxStatus { get; set; }

    /// <summary>Description of the bill.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>List of user emails who can approve the bill.</summary>
    [JsonProperty("approvers")]
    public List<string>? Approvers { get; set; }

    /// <summary>Date when the bill was issued, in ISO8601 format.</summary>
    [JsonProperty("issued_date")]
    public string? IssuedDate { get; set; }

    /// <summary>Date when the bill is due, in ISO8601 format.</summary>
    [JsonProperty("due_date")]
    public string? DueDate { get; set; }

    /// <summary>Unique identifier of the vendor associated with the bill.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Unique identifier of the purchase order associated with the bill.</summary>
    [JsonProperty("purchase_order_id")]
    public string? PurchaseOrderId { get; set; }

    /// <summary>List of payments applied to the bill.</summary>
    [JsonProperty("bill_payments")]
    public List<BillPayment>? BillPayments { get; set; }

    /// <summary>External identifier for this bill in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>List of file attachments associated with the bill.</summary>
    [JsonProperty("attachments")]
    public List<Attachment>? Attachments { get; set; }

    /// <summary>List of line items on the bill.</summary>
    [JsonProperty("line_items")]
    public List<BillLineItem>? LineItems { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

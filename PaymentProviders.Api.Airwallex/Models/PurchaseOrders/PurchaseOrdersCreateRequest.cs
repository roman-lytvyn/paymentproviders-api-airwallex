using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Purchase Order Creation Payload.</summary>
public class PurchaseOrdersCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. To prevent accidental duplication, clients should generate a random UUID.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>External identifier for this purchase order in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Unique identifier of the legal entity associated with the purchase order.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Unique identifier of the vendor associated with the purchase order.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Unique reference number for the purchase order.</summary>
    [JsonProperty("purchase_order_number")]
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Currency code for the purchase order.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Email of the purchase order owner.</summary>
    [JsonProperty("owner_email")]
    public string? OwnerEmail { get; set; }

    /// <summary>Defines the schedule and duration for a recurring purchase order.</summary>
    [JsonProperty("recurrence")]
    public PurchaseOrdersCreateRequestRecurrence? Recurrence { get; set; }

    /// <summary>List of line items in the purchase order.</summary>
    [JsonProperty("line_items")]
    public List<PurchaseOrdersCreateRequestLineItemsItem>? LineItems { get; set; }

    /// <summary>Description of the purchase order.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Note for the purchase order.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Net payment terms in days.</summary>
    [JsonProperty("net_payment_terms_in_days")]
    public long? NetPaymentTermsInDays { get; set; }

    /// <summary>Date when the vendor will deliver the goods or services. This can be either ISO8601 Date or DateTime format. Dates without time are interpreted as midnight UTC.</summary>
    [JsonProperty("promise_date")]
    public string? PromiseDate { get; set; }

    /// <summary>Purchase Order Contact Information.</summary>
    [JsonProperty("contacts")]
    public PurchaseOrdersCreateRequestContacts? Contacts { get; set; }

    /// <summary>List of file IDs to attach to the purchase order. Upload each file with Upload a file first, setting <c>purpose</c> to <c>SPEND_ATTACHMENT</c>.</summary>
    [JsonProperty("attachments")]
    public List<string>? Attachments { get; set; }
}

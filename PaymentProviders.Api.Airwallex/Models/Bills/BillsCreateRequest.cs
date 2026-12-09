using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bill creation payload.</summary>
public class BillsCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. To prevent accidental duplication, clients should generate a random UUID.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>External identifier for this bill in your system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Unique identifier of the legal entity associated with the bill.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Unique identifier of the vendor associated with the bill.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Invoice number associated with the bill.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Date when the bill was issued, in ISO8601 format.</summary>
    [JsonProperty("issued_date")]
    public string? IssuedDate { get; set; }

    /// <summary>Date when the bill is due, in ISO8601 format.</summary>
    [JsonProperty("due_date")]
    public string? DueDate { get; set; }

    /// <summary>Currency of the bill, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Tax status for bill creation.</summary>
    /// <seealso cref="BillsCreateRequestTaxStatus"/>
    [JsonProperty("tax_status")]
    public string? TaxStatus { get; set; }

    /// <summary>Sync status for an accounting system.</summary>
    /// <seealso cref="SyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>List of line items on the bill.</summary>
    [JsonProperty("line_items")]
    public List<BillsCreateRequestLineItemsItem>? LineItems { get; set; }

    /// <summary>Description of the bill.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Unique identifier of the purchase order associated with the bill.</summary>
    [JsonProperty("purchase_order_id")]
    public string? PurchaseOrderId { get; set; }

    /// <summary>List of file IDs to attach to the bill. Upload each file with Upload a file first, setting <c>purpose</c> to <c>SPEND_ATTACHMENT</c>.</summary>
    [JsonProperty("attachments")]
    public List<string>? Attachments { get; set; }
}

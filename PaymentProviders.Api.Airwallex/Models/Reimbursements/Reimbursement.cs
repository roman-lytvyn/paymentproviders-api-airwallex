using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Represents an individual reimbursement request for out-of-pocket purchases. Contains transaction details, supporting documentation, and accounting categorization for reimbursement processing and approval workflows.</summary>
public class Reimbursement
{
    /// <summary>Unique identifier of the reimbursement.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>User-provided description or purpose of the amount being reimbursed. Typically includes business justification, trip purpose, or transaction details.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Name of the merchant or service provider where the purchase was made.</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>Total amount of the original purchase in the transaction currency, including all taxes.</summary>
    [JsonProperty("transaction_amount")]
    public string? TransactionAmount { get; set; }

    /// <summary>Currency of the original transaction, as an ISO 4217 currency code. May differ from your account's billing currency. Null when currency information is not available.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>Amount claimed for reimbursement, including all taxes. This is the amount charged to your card or paid out-of-pocket, and may differ from the transaction amount due to currency conversion or exchange rate differences.</summary>
    [JsonProperty("billing_amount")]
    public string? BillingAmount { get; set; }

    /// <summary>Date of the original purchase or service delivery in ISO8601 format. This is not the submission date.</summary>
    [JsonProperty("transaction_date")]
    public string? TransactionDate { get; set; }

    /// <summary>Breakdown of the reimbursement into individual line items, each with its own amount, tax details, and accounting categorization. The sum of all line item amounts equals the total transaction amount.</summary>
    [JsonProperty("line_items")]
    public List<ReimbursementLineItem>? LineItems { get; set; }

    /// <summary>Supporting documents uploaded for this reimbursement, such as receipts, invoices, and boarding passes.</summary>
    [JsonProperty("attachments")]
    public List<Attachment>? Attachments { get; set; }

    /// <summary>Comments and notes related to this reimbursement, added during the review and approval process.</summary>
    [JsonProperty("comments")]
    public List<Comment>? Comments { get; set; }

    /// <summary>Accounting categories and custom fields assigned to this reimbursement for categorization and reporting.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<AccountingFieldSelection>? AccountingFieldSelections { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Attendees associated with this reimbursement, including internal employees and external guests.</summary>
    [JsonProperty("attendees")]
    public List<Attendee>? Attendees { get; set; }
}

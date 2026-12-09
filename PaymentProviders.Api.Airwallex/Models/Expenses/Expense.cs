using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Expense
{
    /// <summary>Unique identifier of the expense.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the Airwallex account that owns this expense. This determines which account the expense amount is debited from.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Unique identifier of the legal entity associated with this expense. Used for accounting segregation and compliance reporting across different legal entities.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Unique identifier of the Airwallex card used to make this purchase. Links the expense to the specific card and cardholder for tracking and reporting.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Identifies whether the expense was made using a company card or an employee card. Possible values are <c>COMPANY</c> and <c>EMPLOYEE</c>.</summary>
    /// <seealso cref="ExpenseCardType"/>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>Current approval status of the expense. Additional values may appear; implementations should handle unknown values gracefully.</summary>
    /// <seealso cref="ExpenseStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Details of the original card transaction associated with an expense, including the authorization status, amount, and currency.</summary>
    [JsonProperty("card_transaction")]
    public CardTransaction? CardTransaction { get; set; }

    /// <summary>Expense sync status.</summary>
    /// <seealso cref="ExpenseSyncStatus"/>
    [JsonProperty("sync_status")]
    public string? SyncStatus { get; set; }

    /// <summary>Currency in which the billing amount is charged to your account. This is your account's primary currency, regardless of the original transaction currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Total amount charged to your account in billing currency, including any fees or currency conversion. This may differ from the original transaction amount.</summary>
    [JsonProperty("billing_amount")]
    public string? BillingAmount { get; set; }

    /// <summary>Optional description or memo providing additional context about the expense. Often includes the business purpose or additional details about the purchase.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Name of the payee for this expense. Not linked to your accounting system.</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Invoice number associated with the expense.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Email addresses of users authorized to approve this expense. An empty array indicates no approval is required or the expense has already been approved.</summary>
    [JsonProperty("approvers")]
    public List<string>? Approvers { get; set; }

    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp for when the resource was updated in ISO8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Timestamp when the transaction was settled, in ISO8601 format. Null if transaction is still pending settlement.</summary>
    [JsonProperty("settled_at")]
    public string? SettledAt { get; set; }

    /// <summary>Merchant accounting field selection assigned to this expense for reporting and categorization in your accounting system.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<ExpenseAccountingFieldSelectionsItem>? AccountingFieldSelections { get; set; }

    /// <summary>Receipt images and supporting documents uploaded for this expense. Commonly used for compliance and approval workflows.</summary>
    [JsonProperty("attachments")]
    public List<Attachment>? Attachments { get; set; }

    /// <summary>Breakdown of the expense into detailed line items with individual accounting categories. The sum of all line item amounts should equal the total expense amount.</summary>
    [JsonProperty("line_items")]
    public List<ExpenseLineItem>? LineItems { get; set; }

    /// <summary>Conversation thread and notes about this expense, typically used for approval workflows and clarifications between cardholders and approvers.</summary>
    [JsonProperty("comments")]
    public List<Comment>? Comments { get; set; }

    /// <summary>Attendees associated with this expense, including internal employees and external guests.</summary>
    [JsonProperty("attendees")]
    public List<Attendee>? Attendees { get; set; }
}

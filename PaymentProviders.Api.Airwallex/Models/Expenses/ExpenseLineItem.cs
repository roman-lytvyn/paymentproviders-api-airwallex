using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Individual line item within an expense representing a specific component or breakdown. Allows for detailed categorization and accounting treatment of different parts of a single expense.</summary>
public class ExpenseLineItem
{
    /// <summary>Unique identifier of the expense line item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Amount of this line item in the transaction currency, including all taxes. Represents the actual expense amount for this specific component of the overall expense.</summary>
    [JsonProperty("transaction_amount")]
    public string? TransactionAmount { get; set; }

    /// <summary>Optional description providing details about this specific line item. Helps explain what this component of the expense represents for accounting and approval purposes.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Accounting and categorization fields assigned to this specific line item. Allows for different accounting treatment of individual components within a single expense.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<AccountingFieldSelection>? AccountingFieldSelections { get; set; }
}

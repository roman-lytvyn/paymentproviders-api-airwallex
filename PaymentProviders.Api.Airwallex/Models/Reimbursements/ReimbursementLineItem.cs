using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Individual line item within a reimbursement representing a specific reimbursement line. Allows for detailed itemized breakdown with separate accounting categorization and tax handling.</summary>
public class ReimbursementLineItem
{
    /// <summary>Unique identifier of the reimbursement line item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Amount of this line item, including all taxes.</summary>
    [JsonProperty("billing_amount")]
    public string? BillingAmount { get; set; }

    /// <summary>Amount of this line item in the transaction currency.</summary>
    [JsonProperty("transaction_amount")]
    public string? TransactionAmount { get; set; }

    /// <summary>Tax amount included in the line item transaction amount. Null when tax information is not available.</summary>
    [JsonProperty("tax_amount")]
    public string? TaxAmount { get; set; }

    /// <summary>Accounting and categorization fields assigned to this specific line item. Allows for different accounting treatment of individual lines within a single reimbursement.</summary>
    [JsonProperty("accounting_field_selections")]
    public List<AccountingFieldSelection>? AccountingFieldSelections { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>List of accounting fields selected for the line item.</summary>
public class PurchaseOrdersCreateRequestLineItemsItemAccountingFieldSelectionsItem
{
    /// <summary>Type of accounting field selection.</summary>
    /// <seealso cref="PurchaseOrdersCreateRequestLineItemsItemAccountingFieldSelectionsItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Unique identifier of the general ledger (GL) account, tax code, or accounting field value to assign to this line item. The required <c>id</c> depends on <c>type</c>: use List General Ledger Accounts for <c>GENERAL_LEDGER_ACCOUNT</c>, List Tax Codes for <c>TAX_CODE</c>, or List Accounting Field Values for <c>OTHER</c>.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }
}

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of accounting field.</summary>
public static class AccountingFieldSelectionType
{
    /// <summary>General ledger (GL) account assigned to the line item.</summary>
    public const string GeneralLedgerAccount = "GENERAL_LEDGER_ACCOUNT";

    /// <summary>Tax code applied to the line item.</summary>
    public const string TaxCode = "TAX_CODE";

    /// <summary>Custom accounting field defined in your ERP. The field name is provided in <c>name</c>.</summary>
    public const string Other = "OTHER";
}

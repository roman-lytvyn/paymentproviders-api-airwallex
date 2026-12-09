namespace PaymentProviders.Api.Airwallex.Models;

public static class AmountType
{
    /// <summary>Amount to be paid from the Linked Account is variable. A max_amount_per_transaction is recommended.</summary>
    public const string Variable = "VARIABLE";

    /// <summary>Amount to be paid from the Linked Account is fixed. A specific fixed_amount_per_transaction is required.</summary>
    public const string Fixed = "FIXED";
}

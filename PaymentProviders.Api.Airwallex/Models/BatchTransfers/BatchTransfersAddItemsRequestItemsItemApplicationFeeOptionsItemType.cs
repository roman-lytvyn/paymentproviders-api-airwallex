namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Define the type of fee calculation. If the <c>source_type</c> is <c>CONVERSION</c>, then the type must be <c>PERCENTAGE</c>.</summary>
public static class BatchTransfersAddItemsRequestItemsItemApplicationFeeOptionsItemType
{
    public const string Fixed = "FIXED";

    public const string Percentage = "PERCENTAGE";
}

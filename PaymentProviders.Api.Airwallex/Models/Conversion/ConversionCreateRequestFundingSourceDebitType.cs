namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of deposit you would like to create. If not specified, it will default to DIRECT_DEBIT.</summary>
public static class ConversionCreateRequestFundingSourceDebitType
{
    public const string DirectDebit = "DIRECT_DEBIT";

    public const string FasterDirectDebit = "FASTER_DIRECT_DEBIT";
}

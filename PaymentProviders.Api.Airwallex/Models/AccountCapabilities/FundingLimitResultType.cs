namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Deposit type, possible values are DIRECT_DEBIT, FASTER_DIRECT_DEBIT.</summary>
public static class FundingLimitResultType
{
    public const string DirectDebitDeposit = "DIRECT_DEBIT_DEPOSIT";

    public const string FasterDirectDebitDeposit = "FASTER_DIRECT_DEBIT_DEPOSIT";
}

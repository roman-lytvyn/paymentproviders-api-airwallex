namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of the continue type.</summary>
public static class PaymentConsentsVerifyContinueRequestType
{
    public const string RetryMicroDebit = "retry_micro_debit";

    public const string VerifyMicroDeposits = "verify_micro_deposits";
}

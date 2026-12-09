namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Set this field to simulate a failed transaction with the specific failure reason.</summary>
public static class SimulatedIssuingCreateRequestTransactionFailureReason
{
    public const string CardholderVerificationFailed = "CARDHOLDER_VERIFICATION_FAILED";

    public const string CvvInvalid = "CVV_INVALID";

    public const string InvalidExpiryDate = "INVALID_EXPIRY_DATE";

    public const string PinInvalid = "PIN_INVALID";

    public const string PinRetriesExceeded = "PIN_RETRIES_EXCEEDED";

    public const string TransactionBlocked = "TRANSACTION_BLOCKED";
}

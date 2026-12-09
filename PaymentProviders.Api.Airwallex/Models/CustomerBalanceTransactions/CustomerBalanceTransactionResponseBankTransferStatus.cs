namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the bank transfer. One of: - <c>RECEIVED</c> - The funds have been received. - <c>PENDING_REVIEW</c> - The bank transfer requires review before it can be accepted. Airwallex will send you a Request for Information (RFI) — you must respond to the RFI for the fund to be applied to the payment. Review may take several days. - <c>FAILED</c> - The bank transfer was rejected during review or by the bank. - <c>SUCCEEDED</c> - The bank transfer has been accepted.</summary>
public static class CustomerBalanceTransactionResponseBankTransferStatus
{
    public const string Received = "RECEIVED";

    public const string PendingReview = "PENDING_REVIEW";

    public const string Failed = "FAILED";

    public const string Succeeded = "SUCCEEDED";
}

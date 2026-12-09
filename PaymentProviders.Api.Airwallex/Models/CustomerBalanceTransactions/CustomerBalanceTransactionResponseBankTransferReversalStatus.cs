namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of the bank transfer reversal. One of: - <c>CREATED</c> - The reversal has been created. - <c>PENDING_REVIEW</c> - The reversal requires review before it can proceed. Airwallex will send you a Request for Information (RFI) — you must respond to the RFI for the funds to be returned to the payer. Review may take several days. - <c>FAILED</c> - The reversal failed and the funds were not returned to the payer. It was rejected during Airwallex review or by the bank. See <c>failure_reason</c> and <c>failure_code</c> for details. - <c>SUCCEEDED</c> - The reversal has succeeded.</summary>
public static class CustomerBalanceTransactionResponseBankTransferReversalStatus
{
    public const string Created = "CREATED";

    public const string PendingReview = "PENDING_REVIEW";

    public const string Failed = "FAILED";

    public const string Succeeded = "SUCCEEDED";
}

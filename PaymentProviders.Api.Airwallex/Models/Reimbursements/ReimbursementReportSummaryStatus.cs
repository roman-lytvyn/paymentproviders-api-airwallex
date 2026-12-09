namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Current status of the reimbursement report. Additional values may appear; implementations should handle unknown values gracefully.</summary>
public static class ReimbursementReportSummaryStatus
{
    public const string Draft = "DRAFT";

    public const string AwaitingApproval = "AWAITING_APPROVAL";

    public const string AwaitingPayment = "AWAITING_PAYMENT";

    public const string PaymentInProgress = "PAYMENT_IN_PROGRESS";

    public const string Paid = "PAID";

    public const string Deleted = "DELETED";

    public const string Rejected = "REJECTED";

    public const string MarkedAsPaid = "MARKED_AS_PAID";
}

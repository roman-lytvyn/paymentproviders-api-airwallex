namespace PaymentProviders.Api.Airwallex.Models;

public static class ReimbursementsListReportsStatus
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

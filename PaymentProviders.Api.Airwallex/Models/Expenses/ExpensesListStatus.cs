namespace PaymentProviders.Api.Airwallex.Models;

public static class ExpensesListStatus
{
    public const string Draft = "DRAFT";

    public const string AwaitingApproval = "AWAITING_APPROVAL";

    public const string Rejected = "REJECTED";

    public const string Approved = "APPROVED";

    public const string Archived = "ARCHIVED";

    public const string Deleted = "DELETED";
}

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Current approval status of the expense. Additional values may appear; implementations should handle unknown values gracefully.</summary>
public static class ExpenseStatus
{
    public const string Draft = "DRAFT";

    public const string AwaitingApproval = "AWAITING_APPROVAL";

    public const string Rejected = "REJECTED";

    public const string Approved = "APPROVED";

    public const string Archived = "ARCHIVED";

    public const string Deleted = "DELETED";
}

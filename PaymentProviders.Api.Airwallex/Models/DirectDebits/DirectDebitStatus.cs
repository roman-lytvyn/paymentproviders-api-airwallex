namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of direct debit transaction.</summary>
public static class DirectDebitStatus
{
    public const string New = "NEW";

    public const string InReview = "IN_REVIEW";

    public const string Pending = "PENDING";

    public const string Settled = "SETTLED";

    public const string Rejected = "REJECTED";

    public const string Returned = "RETURNED";
}

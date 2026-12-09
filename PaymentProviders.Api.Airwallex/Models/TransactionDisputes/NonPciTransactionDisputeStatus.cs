namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The latest status of the dispute. Learn more about the dispute statuses.</summary>
public static class NonPciTransactionDisputeStatus
{
    public const string Draft = "DRAFT";

    public const string Expired = "EXPIRED";

    public const string Submitted = "SUBMITTED";

    public const string Rejected = "REJECTED";

    public const string Canceled = "CANCELED";

    public const string InProgress = "IN_PROGRESS";

    public const string Won = "WON";

    public const string Lost = "LOST";
}

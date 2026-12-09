namespace PaymentProviders.Api.Airwallex.Models;

public static class TransactionDisputesListStatus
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

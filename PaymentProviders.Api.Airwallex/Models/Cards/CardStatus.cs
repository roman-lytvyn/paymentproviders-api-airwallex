namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Current card status. See Card Status for definitions.</summary>
public static class CardStatus
{
    public const string Pending = "PENDING";

    public const string Failed = "FAILED";

    public const string Inactive = "INACTIVE";

    public const string Active = "ACTIVE";

    public const string Lost = "LOST";

    public const string Stolen = "STOLEN";

    public const string Closed = "CLOSED";

    public const string Blocked = "BLOCKED";

    public const string Expired = "EXPIRED";

    public const string Unknown = "UNKNOWN";
}

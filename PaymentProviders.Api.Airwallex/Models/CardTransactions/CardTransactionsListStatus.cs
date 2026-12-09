namespace PaymentProviders.Api.Airwallex.Models;

public static class CardTransactionsListStatus
{
    public const string Authorized = "AUTHORIZED";

    public const string Cleared = "CLEARED";

    public const string Declined = "DECLINED";

    public const string Expired = "EXPIRED";

    public const string Reversed = "REVERSED";

    public const string Verified = "VERIFIED";

    public const string Unknown = "UNKNOWN";
}

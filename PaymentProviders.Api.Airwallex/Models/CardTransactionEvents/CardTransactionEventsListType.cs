namespace PaymentProviders.Api.Airwallex.Models;

public static class CardTransactionEventsListType
{
    public const string Authorization = "AUTHORIZATION";

    public const string Clearing = "CLEARING";

    public const string ReversalAuth = "REVERSAL_AUTH";

    public const string Unknown = "UNKNOWN";
}

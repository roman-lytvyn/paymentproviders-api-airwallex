namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card type - <c>PREPAID</c>, <c>DEBIT</c>, <c>CREDIT</c> or <c>DEFERRED_DEBIT</c>. <c>DEFERRED_DEBIT</c> is Deferred Debit card available for OTA (Online Travel Agent) customers only in UK/Europe countries. If card type is not set, the default card type which is a part of your account setting will be used.</summary>
public static class NonPciCardProgramType
{
    public const string Unknown = "UNKNOWN";

    public const string Debit = "DEBIT";

    public const string Prepaid = "PREPAID";

    public const string Credit = "CREDIT";

    public const string DeferredDebit = "DEFERRED_DEBIT";
}

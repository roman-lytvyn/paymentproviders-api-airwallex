namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of the cardholder.</summary>
public static class NonPciCardholderStatus
{
    /// <summary>Cardholder record has incomplete information or more data is required to move them to READY.</summary>
    public const string Incomplete = "INCOMPLETE";

    /// <summary>Cardholder is currently in review.</summary>
    public const string Pending = "PENDING";

    /// <summary>Cardholder is ready to be issued cards.</summary>
    public const string Ready = "READY";

    /// <summary>Cardholder record has been disabled.</summary>
    public const string Disabled = "DISABLED";

    /// <summary>Cardholder record has been deleted.</summary>
    public const string Deleted = "DELETED";
}

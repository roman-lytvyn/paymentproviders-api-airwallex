namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The user’s service type of their agreement. Default to FULL.</summary>
public static class ServiceAgreementType
{
    /// <summary>FULL service agreement creates a service relationship between Airwallex and the account holder.</summary>
    public const string Full = "FULL";

    /// <summary>RECIPIENT service agreement clarifies that there is no service relationship between Airwallex and the recipient, and that the recipient’s relationship is with the platform. This service agreement type is required for creating Ledger Account.</summary>
    public const string Recipient = "RECIPIENT";
}

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Vendor status.</summary>
public static class Status
{
    public const string Draft = "DRAFT";

    public const string AwaitingApproval = "AWAITING_APPROVAL";

    public const string Active = "ACTIVE";

    public const string Archived = "ARCHIVED";
}

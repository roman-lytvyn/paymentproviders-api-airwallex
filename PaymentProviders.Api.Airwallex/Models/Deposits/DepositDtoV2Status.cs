namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Status of this deposit.</summary>
public static class DepositDtoV2Status
{
    public const string Pending = "PENDING";

    public const string Settled = "SETTLED";

    public const string Rejected = "REJECTED";

    public const string Reversed = "REVERSED";
}

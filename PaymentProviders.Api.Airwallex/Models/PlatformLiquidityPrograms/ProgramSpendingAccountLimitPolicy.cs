namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Policy controlling whether local spending limits are enforced.</summary>
public static class ProgramSpendingAccountLimitPolicy
{
    public const string Bypassed = "BYPASSED";

    public const string Enforced = "ENFORCED";
}

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Default action when remote auth failed.</summary>
public static class NonPciRemoteAuthConfigDefaultAction
{
    public const string Authorized = "AUTHORIZED";

    public const string Declined = "DECLINED";
}

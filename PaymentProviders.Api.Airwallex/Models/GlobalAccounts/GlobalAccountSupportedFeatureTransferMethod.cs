namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Transfer method in which a deposit can be received or a direct debit can be initiated. Not applicable for stablecoin global accounts — field is absent from JSON for stablecoin entries.</summary>
public static class GlobalAccountSupportedFeatureTransferMethod
{
    public const string Local = "LOCAL";

    public const string Swift = "SWIFT";
}

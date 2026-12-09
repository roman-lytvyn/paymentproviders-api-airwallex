namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of action to be taken.</summary>
public static class NextActionForGaAliasType
{
    public const string SubmitVerificationCode = "submit_verification_code";

    public const string RequestNewVerificationCode = "request_new_verification_code";

    public const string CompletePort = "complete_port";
}

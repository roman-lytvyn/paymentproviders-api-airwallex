namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The status of the flow instance.</summary>
public static class AuthorizedAWXHostedFlowStatus
{
    public const string Init = "INIT";

    public const string Processing = "PROCESSING";

    public const string Finished = "FINISHED";
}

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The <c>status</c> of the flow instance.</summary>
public static class AWXHostedFlowStatus
{
    public const string Init = "INIT";

    public const string Processing = "PROCESSING";

    public const string Finished = "FINISHED";
}

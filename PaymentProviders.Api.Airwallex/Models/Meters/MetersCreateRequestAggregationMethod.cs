namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of aggregation to perform, based on each event's <c>properties</c> value.</summary>
public static class MetersCreateRequestAggregationMethod
{
    /// <summary>Sum up the value of each event.</summary>
    public const string Sum = "SUM";

    /// <summary>Maximum of all event values.</summary>
    public const string Max = "MAX";

    /// <summary>The value of the last event.</summary>
    public const string Last = "LAST";

    /// <summary>Count the number of events.</summary>
    public const string Count = "COUNT";

    /// <summary>Count the number of unique events.</summary>
    public const string Unique = "UNIQUE";
}

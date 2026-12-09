using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Defines the schedule and duration for a recurring purchase order.</summary>
public class PurchaseOrdersCreateRequestRecurrence
{
    /// <summary>Frequency for recurring purchase orders.</summary>
    /// <seealso cref="PurchaseOrdersCreateRequestRecurrenceFrequency"/>
    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    /// <summary>Number of occurrences for recurring purchase orders.</summary>
    [JsonProperty("iterations")]
    public long? Iterations { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationAmendment
{
    /// <summary>A unique identifier of the amendment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Contact information for the primary contact of the Airwallex specified account.</summary>
    [JsonProperty("primary_contact")]
    public SimulationPrimaryContact? PrimaryContact { get; set; }

    /// <summary>Status of the amendment. One of <c>PENDING</c>, <c>APPROVED</c>, <c>REJECTED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for.</summary>
    [JsonProperty("store_details")]
    public SimulationStoreDetails? StoreDetails { get; set; }

    /// <summary>Target of the amendment.</summary>
    /// <seealso cref="Target"/>
    [JsonProperty("target")]
    public string? Target { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A set of original information received from the local clearing system.</summary>
public class SimulationProviderFailureDetails
{
    /// <summary>The original error code received from the local clearing system.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The local clearing system used for the direct debit deposit. Possible values are <c>AU_BECS</c>, <c>US_ACH</c>, <c>GB_BACS</c>, <c>EU_SEPA</c>.</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>The original error message received from the local clearing system.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}

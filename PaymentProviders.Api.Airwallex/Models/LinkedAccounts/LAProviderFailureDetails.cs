using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A set of original information received from the local clearing system.</summary>
public class LAProviderFailureDetails
{
    /// <summary>The original error code received from the local clearing system.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The local clearing system that reported the failure.</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>The original error message received from the local clearing system.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}

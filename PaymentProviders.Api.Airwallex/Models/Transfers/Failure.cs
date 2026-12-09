using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Failure details if the transfer is in an error state.</summary>
public class Failure
{
    /// <summary>Failure code.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Failure message.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Additional failure details.</summary>
    [JsonProperty("details")]
    public FailureDetails? Details { get; set; }
}

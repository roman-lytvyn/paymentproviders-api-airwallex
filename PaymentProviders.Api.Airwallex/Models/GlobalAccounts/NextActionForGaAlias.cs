using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the next action to be taken.</summary>
public class NextActionForGaAlias
{
    /// <summary>The expiration time of the verification code in ISO8601 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Remaining attempts you have to submit the verification code. When this reaches 0, the code becomes invalid and you must call Request new verification code for an alias to generate a new one.</summary>
    [JsonProperty("remaining_attempts")]
    public long? RemainingAttempts { get; set; }

    /// <summary>Type of action to be taken.</summary>
    /// <seealso cref="NextActionForGaAliasType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

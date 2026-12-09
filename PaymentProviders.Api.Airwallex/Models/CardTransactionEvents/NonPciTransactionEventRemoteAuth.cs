using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Data related to remote authentication, present when the transaction was processed via Remote Auth. Null or absent otherwise.</summary>
public class NonPciTransactionEventRemoteAuth
{
    /// <summary>The response status of the remote auth call. One of: <c>AUTHORIZED</c>, <c>DECLINED</c>.</summary>
    [JsonProperty("response")]
    public string? Response { get; set; }

    /// <summary>Reason for the remote authorization decision.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Response time of remote authorization in milliseconds.</summary>
    [JsonProperty("duration_ms")]
    public long? DurationMs { get; set; }

    /// <summary>Indicates whether the remote auth call timed out before a response was received.</summary>
    [JsonProperty("timed_out")]
    public bool? TimedOut { get; set; }

    /// <summary>Indicates whether the fallback/default action from the remote auth configuration was applied.</summary>
    [JsonProperty("default_response_used")]
    public bool? DefaultResponseUsed { get; set; }
}

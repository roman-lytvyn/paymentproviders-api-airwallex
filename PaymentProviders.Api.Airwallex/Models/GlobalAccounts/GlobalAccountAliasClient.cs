using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountAliasClient
{
    /// <summary>Global account ID.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>Alias ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Local clearing system to be registered with.</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Details of the next action to be taken.</summary>
    [JsonProperty("next_action")]
    public NextActionForGaAlias? NextAction { get; set; }

    /// <summary>Explanation for the status of the Alias. If there are no additional details, we will return null.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique request ID specified in the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Alias status.</summary>
    /// <seealso cref="GlobalAccountAliasClientStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Alias type.</summary>
    /// <seealso cref="GlobalAccountAliasClientType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Alias value.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}

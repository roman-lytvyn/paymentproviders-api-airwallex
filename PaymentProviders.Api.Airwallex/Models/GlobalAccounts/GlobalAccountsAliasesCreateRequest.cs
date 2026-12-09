using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsAliasesCreateRequest
{
    /// <summary>Local clearing system to be registered with.</summary>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Unique request ID.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Alias type.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Alias value.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}

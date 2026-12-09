using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class IssuingConfigUpdateRequestRemoteCallConfigMethodsItem
{
    /// <summary>Name of the method being configured.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Path that will be combined with url for remote calls.</summary>
    [JsonProperty("path")]
    public string? Path { get; set; }
}

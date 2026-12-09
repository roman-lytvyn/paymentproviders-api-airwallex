using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>FPS information.</summary>
public class Fps
{
    /// <summary>The specific FPS flow to use. Currently only support <c>qrcode</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }
}

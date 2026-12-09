using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ErrorDetail
{
    /// <summary>Error code.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Error description.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}

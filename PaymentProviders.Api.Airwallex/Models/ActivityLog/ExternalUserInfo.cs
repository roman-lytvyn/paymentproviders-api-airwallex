using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Operator info of the user trigger the event.</summary>
public class ExternalUserInfo
{
    /// <summary>User email.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>User mobile.</summary>
    [JsonProperty("mobile")]
    public string? Mobile { get; set; }

    /// <summary>Type of the operator user.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

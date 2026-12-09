using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Session info of where and what device trigger the event.</summary>
public class ExternalSessionInfo
{
    /// <summary>Web browser or Airwallex app, derived from User agent info.</summary>
    [JsonProperty("application")]
    public string? Application { get; set; }

    /// <summary>Ip address.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>Location info derived from ip address.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Operating system info.</summary>
    [JsonProperty("operating_system")]
    public string? OperatingSystem { get; set; }

    /// <summary>User agent info.</summary>
    [JsonProperty("user_agent")]
    public string? UserAgent { get; set; }
}

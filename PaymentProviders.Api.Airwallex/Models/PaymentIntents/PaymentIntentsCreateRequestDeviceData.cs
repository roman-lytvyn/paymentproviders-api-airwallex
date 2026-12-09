using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Client device information applicable when <c>payment_method</c> is set. It is recommended to provide this data for risk analysis.</summary>
public class PaymentIntentsCreateRequestDeviceData
{
    /// <summary>Accept header value.</summary>
    [JsonProperty("accept_header")]
    public string? AcceptHeader { get; set; }

    /// <summary>Browser specific data.</summary>
    [JsonProperty("browser")]
    public PaymentIntentsCreateRequestDeviceDataBrowser? Browser { get; set; }

    /// <summary>Device unique identifier or Advertisement unique identifier or IMEI.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Public IP address, both IPv4 and IPv6 are supported.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>Language or locale.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>Location data.</summary>
    [JsonProperty("location")]
    public PaymentIntentsCreateRequestDeviceDataLocation? Location { get; set; }

    /// <summary>Mobile specific data.</summary>
    [JsonProperty("mobile")]
    public PaymentIntentsCreateRequestDeviceDataMobile? Mobile { get; set; }

    /// <summary>Screen color depth in bits.</summary>
    [JsonProperty("screen_color_depth")]
    public long? ScreenColorDepth { get; set; }

    /// <summary>Screen height in pixels.</summary>
    [JsonProperty("screen_height")]
    public long? ScreenHeight { get; set; }

    /// <summary>Screen width in pixels.</summary>
    [JsonProperty("screen_width")]
    public long? ScreenWidth { get; set; }

    /// <summary>Timezone offset to UTC in hours, with added minutes if necessary.</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }
}

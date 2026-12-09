using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Mobile specific data.</summary>
public class PaymentConsentsVerifyRequestDeviceDataMobile
{
    /// <summary>Device model.</summary>
    [JsonProperty("device_model")]
    public string? DeviceModel { get; set; }

    /// <summary>OS type.</summary>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }

    /// <summary>OS version.</summary>
    [JsonProperty("os_version")]
    public string? OsVersion { get; set; }
}

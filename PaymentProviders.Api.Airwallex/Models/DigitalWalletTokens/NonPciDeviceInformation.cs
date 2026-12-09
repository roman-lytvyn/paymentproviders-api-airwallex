using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information related to the device associated with the token.</summary>
public class NonPciDeviceInformation
{
    /// <summary>The identifier for the device associated with the token.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Type of device associated with the token One of <c>MOBILE_PHONE</c>, <c>TABLET</c>, <c>WATCH</c>, <c>MOBILEPHONE_OR_TABLET</c>, <c>PC</c>.</summary>
    /// <seealso cref="NonPciDeviceInformationDeviceType"/>
    [JsonProperty("device_type")]
    public string? DeviceType { get; set; }
}

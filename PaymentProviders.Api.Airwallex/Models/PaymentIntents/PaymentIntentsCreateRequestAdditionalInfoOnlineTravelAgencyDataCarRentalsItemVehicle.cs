using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The details of the vehicle.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemVehicle
{
    /// <summary>Condition of the vehicle. One of <c>GOOD</c>, <c>FAIR</c>, <c>POOR</c>.</summary>
    [JsonProperty("condition")]
    public string? Condition { get; set; }

    /// <summary>License plate number.</summary>
    [JsonProperty("license_plate")]
    public string? LicensePlate { get; set; }

    /// <summary>Year of manufacture.</summary>
    [JsonProperty("manufacture_year")]
    public string? ManufactureYear { get; set; }

    /// <summary>Manufacturer of the vehicle.</summary>
    [JsonProperty("manufacturer")]
    public string? Manufacturer { get; set; }

    /// <summary>Model of the vehicle.</summary>
    [JsonProperty("model")]
    public string? Model { get; set; }

    /// <summary>Vehicle Identification Number.</summary>
    [JsonProperty("vin")]
    public string? Vin { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Customer information.</summary>
public class SimulationCustomerInformation
{
    /// <summary>Customer billing address.</summary>
    [JsonProperty("billing_address")]
    public string? BillingAddress { get; set; }

    /// <summary>Customer device unique identifier.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Customer email.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer ip.</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>Customer name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Customer phone number.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Vendor Contact.</summary>
public class VendorsCreateRequestContactsItem
{
    /// <summary>Full name of the vendor contact.</summary>
    [JsonProperty("contact_name")]
    public string? ContactName { get; set; }

    /// <summary>Email address of the vendor contact.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Phone number in E.164 format.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

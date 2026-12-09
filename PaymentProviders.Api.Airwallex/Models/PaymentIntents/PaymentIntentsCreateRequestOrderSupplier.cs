using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Deprecated. Use <c>order.sellers</c> instead.</summary>
public class PaymentIntentsCreateRequestOrderSupplier
{
    /// <summary>Address of the supplier.</summary>
    [JsonProperty("address")]
    public PaymentIntentsCreateRequestOrderSupplierAddress? Address { get; set; }

    /// <summary>Business name of the supplier. Maximum length is 128.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Email address of the supplier.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the supplier. Maximum length is 128.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the supplier. Maximum length is 128.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Phone number of the supplier.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

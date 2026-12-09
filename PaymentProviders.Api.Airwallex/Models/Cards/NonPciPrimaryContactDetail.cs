using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the primary contact of the card.</summary>
public class NonPciPrimaryContactDetail
{
    /// <summary>The email address of the primary contact of the new card.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Full name of the primary contact of the new card.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The mobile number of the primary contact of the new card.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Registered address info.</summary>
public class GlobalAccountsGenerateStatementLetterRequestRegistrationInfoRegisteredAddress
{
    /// <summary>Address line.</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>City/Town.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Country.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Postcode.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State/Province.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}

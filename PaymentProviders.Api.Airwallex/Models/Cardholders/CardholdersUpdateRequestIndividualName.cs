using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The full name of the Individual. Only characters in English are supported.</summary>
public class CardholdersUpdateRequestIndividualName
{
    /// <summary>First name of cardholder.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name for cardholder.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Optional middle name of cardholder.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>Optional title of cardholder.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }
}

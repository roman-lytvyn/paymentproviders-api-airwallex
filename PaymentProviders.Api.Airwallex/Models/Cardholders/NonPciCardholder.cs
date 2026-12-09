using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciCardholder
{
    /// <summary>Unique Identifier for the cardholder.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>Email address of the cardholder.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Details about the cardholder. Only relevant for individual cardholder type.</summary>
    [JsonProperty("individual")]
    public NonPciIndividual? Individual { get; set; }

    /// <summary>The mobile number of the cardholder.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>Postal address for the cardholder.</summary>
    [JsonProperty("postal_address")]
    public NonPciAddress? PostalAddress { get; set; }

    /// <summary>The status of the cardholder.</summary>
    /// <seealso cref="NonPciCardholderStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The type of cardholder.</summary>
    /// <seealso cref="NonPciCardholderType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

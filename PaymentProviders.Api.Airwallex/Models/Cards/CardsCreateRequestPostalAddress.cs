using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional postal address of physical card delivery. The card will be issued to the cardholder's postal address if this value is not set. The cardholder's address will be used instead if cardholder's postal address does not exist.</summary>
public class CardsCreateRequestPostalAddress
{
    /// <summary>City of address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO country code of address.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Address line 1.</summary>
    [JsonProperty("line1")]
    public string? Line1 { get; set; }

    /// <summary>Address line 2.</summary>
    [JsonProperty("line2")]
    public string? Line2 { get; set; }

    /// <summary>Address postcode or ZIP code.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Address state or region.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CardholdersCreateRequest
{
    /// <summary>Email address of the cardholder.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Details about the cardholder. Only relevant for individual cardholder type.</summary>
    [JsonProperty("individual")]
    public CardholdersCreateRequestIndividual? Individual { get; set; }

    /// <summary>Mobile number of the cardholder.</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>Optional postal address of the cardholder. Only required if different to address and physical cards are to be issued.</summary>
    [JsonProperty("postal_address")]
    public CardholdersCreateRequestPostalAddress? PostalAddress { get; set; }

    /// <summary>The type of cardholder. One of INDIVIDUAL or DELEGATE, which are defined as follows: <c>INDIVIDUAL</c>: A cardholder who is associated with a named individual that is a representative of your business. Can be associated with a personalized or non-personalized card. <c>DELEGATE</c>: A cardholder who may be assigned to non-personalized cards only and acts as an authorized user of the card.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

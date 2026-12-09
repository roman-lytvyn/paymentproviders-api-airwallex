using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the customer making a payment for this Payment Intent.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoEnhancedSchemeDataCustomer
{
    /// <summary>First name of the customer.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the customer.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>A reference number or code supplied by the cardholder to the merchant, which could be used for invoice management at the cardholder's side. Maximum of 17 characters.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}

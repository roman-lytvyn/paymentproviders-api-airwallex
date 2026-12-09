using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Billing information.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodKlarnaBilling
{
    /// <summary>The billing address as it appears on the credit card issuer’s records.</summary>
    [JsonProperty("address")]
    public PaymentIntentsConfirmRequestPaymentMethodKlarnaBillingAddress? Address { get; set; }

    /// <summary>Date of birth of the customer in the format: YYYY-MM-DD.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the customer.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the customer.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Phone number of the customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

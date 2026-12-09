using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Billing information.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGooglepayBilling
{
    /// <summary>The billing address as it appears on the credit card issuer’s records.</summary>
    [JsonProperty("address")]
    public PaymentIntentsConfirmRequestPaymentMethodGooglepayBillingAddress? Address { get; set; }

    /// <summary>Email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the customer. Maximum length is 128.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the customer. Maximum length is 128.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Phone number of the customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the customer making a payment for this Payment Intent. When <c>customer_id</c> is provided in the request you must leave this object empty unless you want to provide <c>additional_info</c> related to the customer for this payment.</summary>
public class PaymentIntentsUpdateRequestCustomer
{
    /// <summary>Address of the customer.</summary>
    [JsonProperty("address")]
    public PaymentIntentsUpdateRequestCustomerAddress? Address { get; set; }

    /// <summary>Business name of the customer.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the customer.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the customer.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Unique identifier of the customer in merchant's system. Maximum length is 64.</summary>
    [JsonProperty("merchant_customer_id")]
    public string? MerchantCustomerId { get; set; }

    /// <summary>Phone number of the customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }
}

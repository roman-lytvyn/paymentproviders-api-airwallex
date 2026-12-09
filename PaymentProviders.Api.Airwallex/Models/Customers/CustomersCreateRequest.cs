using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CustomersCreateRequest
{
    /// <summary>Address of the customer.</summary>
    [JsonProperty("address")]
    public CustomersCreateRequestAddress? Address { get; set; }

    /// <summary>Business name of the customer. Maximum length is 128.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Email address of the customer. Maximum length is 256.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the customer. Maximum length is 128.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Last name of the customer. Maximum length is 128.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Unique identifier of this customer in merchant's system. Maximum length is 64.</summary>
    [JsonProperty("merchant_customer_id")]
    public string? MerchantCustomerId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this customer. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Phone number of the customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

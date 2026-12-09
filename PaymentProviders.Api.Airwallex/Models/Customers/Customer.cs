using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Customer
{
    /// <summary>Address of the customer.</summary>
    [JsonProperty("address")]
    public PaymentAcceptanceAddress? Address { get; set; }

    /// <summary>Business name of the customer.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>Customer's client secret for browser or app. Only returned by Customer create API. The provided client_secret is valid for 60 minutes.</summary>
    [JsonProperty("client_secret")]
    public string? ClientSecret { get; set; }

    /// <summary>Time at which the Customer was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Email address of the Customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the Customer.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Unique identifier for the Customer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Last name of the Customer.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Unique identifier of the Customer in merchant's system. Maximum length is 64.</summary>
    [JsonProperty("merchant_customer_id")]
    public string? MerchantCustomerId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Customer. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Phone number of the Customer.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Unique request identifier specified by the merchant in the last operation.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Last time at which the customer was updated or operated on.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

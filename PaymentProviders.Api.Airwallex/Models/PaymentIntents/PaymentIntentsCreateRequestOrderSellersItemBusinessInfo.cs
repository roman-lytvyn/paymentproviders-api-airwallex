using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The business information of the seller in the merchant's system for risk analysis.</summary>
public class PaymentIntentsCreateRequestOrderSellersItemBusinessInfo
{
    /// <summary>Address of the seller.</summary>
    [JsonProperty("address")]
    public PaymentIntentsCreateRequestOrderSellersItemBusinessInfoAddress? Address { get; set; }

    /// <summary>Email address of the seller.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Phone number of the seller.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The latest customer rating (out of 10) for this seller.</summary>
    [JsonProperty("rating")]
    public decimal? Rating { get; set; }

    /// <summary>The date on which the seller registered in the merchant's system.</summary>
    [JsonProperty("registration_date")]
    public string? RegistrationDate { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItemInsurancesItem
{
    /// <summary>The insurance company name. Maximum length is 100.</summary>
    [JsonProperty("company")]
    public string? Company { get; set; }

    /// <summary>The insurance price in payment intent currency.</summary>
    [JsonProperty("price")]
    public decimal? Price { get; set; }

    /// <summary>The insurance type. One of <c>cancellation</c>, <c>delay</c>, <c>casualty</c>, <c>baggage</c>, and <c>other</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

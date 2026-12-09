using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFerriesItem
{
    /// <summary>The city of the arrival. Maximum length is 100.</summary>
    [JsonProperty("arrival_city")]
    public string? ArrivalCity { get; set; }

    /// <summary>The name of the transportation company.</summary>
    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    /// <summary>The itinerary service class.</summary>
    [JsonProperty("class_of_service")]
    public string? ClassOfService { get; set; }

    /// <summary>The city of the departure. Maximum length is 100.</summary>
    [JsonProperty("departure_city")]
    public string? DepartureCity { get; set; }

    /// <summary>The insurance list for the itinerary.</summary>
    [JsonProperty("insurances")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFerriesItemInsurancesItem>? Insurances { get; set; }

    /// <summary>The identifier of the traveler in the merchant's system. Maximum length is 64.</summary>
    [JsonProperty("passenger_identifier")]
    public string? PassengerIdentifier { get; set; }

    /// <summary>The name of the traveler. Maximum length is 100.</summary>
    [JsonProperty("passenger_name")]
    public string? PassengerName { get; set; }

    /// <summary>The title used before the traveler’s name. One of <c>mr</c>, <c>ms</c>, and <c>mrs</c>.</summary>
    [JsonProperty("passenger_title")]
    public string? PassengerTitle { get; set; }

    /// <summary>The itinerary unit price in payment intent currency.</summary>
    [JsonProperty("price")]
    public decimal? Price { get; set; }

    /// <summary>The estimated arrival datetime in ISO 8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("scheduled_arrival_at")]
    public string? ScheduledArrivalAt { get; set; }

    /// <summary>The departure datetime in ISO 8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("scheduled_departure_at")]
    public string? ScheduledDepartureAt { get; set; }
}

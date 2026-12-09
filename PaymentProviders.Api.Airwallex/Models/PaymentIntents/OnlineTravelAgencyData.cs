using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The additional information for online travel agency data.</summary>
public class OnlineTravelAgencyData
{
    /// <summary>The details of accommodation.</summary>
    [JsonProperty("accommodations")]
    public List<Accommodation>? Accommodations { get; set; }

    /// <summary>The details of the buses travel.</summary>
    [JsonProperty("buses")]
    public List<TravelInfo>? Buses { get; set; }

    /// <summary>The details of the car rental.</summary>
    [JsonProperty("car_rentals")]
    public List<CarRental>? CarRentals { get; set; }

    /// <summary>Details of the customer making a payment for this Payment Intent.</summary>
    [JsonProperty("customer")]
    public OnlineTravelAgencyCustomer? Customer { get; set; }

    /// <summary>The details of the ferries travel.</summary>
    [JsonProperty("ferries")]
    public List<TravelInfo>? Ferries { get; set; }

    /// <summary>The details of the flights.</summary>
    [JsonProperty("flights")]
    public List<Flight>? Flights { get; set; }

    /// <summary>Purchase order related to this Payment Intent.</summary>
    [JsonProperty("order")]
    public OnlineTravelAgencyOrder? Order { get; set; }

    /// <summary>The details of the trains travel.</summary>
    [JsonProperty("trains")]
    public List<TravelInfo>? Trains { get; set; }
}

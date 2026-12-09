using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The additional information for online travel agency data.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyData
{
    /// <summary>The details of accommodation.</summary>
    [JsonProperty("accommodations")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataAccommodationsItem>? Accommodations { get; set; }

    /// <summary>The details of the buses travel.</summary>
    [JsonProperty("buses")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataBusesItem>? Buses { get; set; }

    /// <summary>The details of the car rental.</summary>
    [JsonProperty("car_rentals")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCarRentalsItem>? CarRentals { get; set; }

    /// <summary>Details of the customer making a payment for this Payment Intent.</summary>
    [JsonProperty("customer")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataCustomer? Customer { get; set; }

    /// <summary>The details of the ferries travel.</summary>
    [JsonProperty("ferries")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFerriesItem>? Ferries { get; set; }

    /// <summary>The details of the flights.</summary>
    [JsonProperty("flights")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFlightsItem>? Flights { get; set; }

    /// <summary>Purchase order related to this Payment Intent.</summary>
    [JsonProperty("order")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataOrder? Order { get; set; }

    /// <summary>The details of the trains travel.</summary>
    [JsonProperty("trains")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataTrainsItem>? Trains { get; set; }
}

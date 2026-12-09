using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFlightsItem
{
    /// <summary>IATA code of the arrival airport.</summary>
    [JsonProperty("arrival_airport_code")]
    public string? ArrivalAirportCode { get; set; }

    /// <summary>City where the arrival airport is located.</summary>
    [JsonProperty("arrival_city")]
    public string? ArrivalCity { get; set; }

    /// <summary>Country where the arrival airport is located (ISO 3166-1 alpha-2 code).</summary>
    [JsonProperty("arrival_country")]
    public string? ArrivalCountry { get; set; }

    /// <summary>Class of service. For example <c>Economy</c>, <c>Premium Economy</c>, <c>Business</c>, <c>First</c>.</summary>
    [JsonProperty("class_of_service")]
    public string? ClassOfService { get; set; }

    /// <summary>IATA code of the departure airport.</summary>
    [JsonProperty("departure_airport_code")]
    public string? DepartureAirportCode { get; set; }

    /// <summary>City where the departure airport is located.</summary>
    [JsonProperty("departure_city")]
    public string? DepartureCity { get; set; }

    /// <summary>Country where the departure airport is located (ISO 3166-1 alpha-2 code).</summary>
    [JsonProperty("departure_country")]
    public string? DepartureCountry { get; set; }

    /// <summary>Airline's unique flight number.</summary>
    [JsonProperty("flight_number")]
    public string? FlightNumber { get; set; }

    /// <summary>The list of insurance.</summary>
    [JsonProperty("insurances")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataFlightsItemInsurancesItem>? Insurances { get; set; }

    /// <summary>Passenger email address for communication and confirmations.</summary>
    [JsonProperty("passenger_email")]
    public string? PassengerEmail { get; set; }

    /// <summary>Full legal name of the passenger.</summary>
    [JsonProperty("passenger_name")]
    public string? PassengerName { get; set; }

    /// <summary>Nationality of the passenger (ISO 3166-1 alpha-2 code).</summary>
    [JsonProperty("passenger_nationality")]
    public string? PassengerNationality { get; set; }

    /// <summary>Passenger phone number.</summary>
    [JsonProperty("passenger_phone")]
    public string? PassengerPhone { get; set; }

    /// <summary>Ticket amount excluding tax.</summary>
    [JsonProperty("pre_tax_amount")]
    public decimal? PreTaxAmount { get; set; }

    /// <summary>Scheduled arrival date and time in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("scheduled_arrival_at")]
    public string? ScheduledArrivalAt { get; set; }

    /// <summary>Scheduled departure date and time in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("scheduled_departure_at")]
    public string? ScheduledDepartureAt { get; set; }

    /// <summary>Assigned seat number on the flight.</summary>
    [JsonProperty("seat_number")]
    public string? SeatNumber { get; set; }

    /// <summary>Taxes and fees applied to the ticket price.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>Whether the flight is domestic or international. One of <c>DOMESTIC</c>, <c>INTERNATIONAL</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataAccommodationsItem
{
    /// <summary>The address of this accommodation.</summary>
    [JsonProperty("address")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataAccommodationsItemAddress? Address { get; set; }

    /// <summary>Check-in date, in YYYY-MM-DD format.</summary>
    [JsonProperty("check_in_date")]
    public string? CheckInDate { get; set; }

    /// <summary>Check-out date, in YYYY-MM-DD format.</summary>
    [JsonProperty("check_out_date")]
    public string? CheckOutDate { get; set; }

    /// <summary>Indicates if early check-in was paid for.</summary>
    [JsonProperty("early_checkin")]
    public bool? EarlyCheckin { get; set; }

    /// <summary>Guest email address for communication and confirmations.</summary>
    [JsonProperty("guest_email")]
    public string? GuestEmail { get; set; }

    /// <summary>Full legal name of the guest.</summary>
    [JsonProperty("guest_name")]
    public string? GuestName { get; set; }

    /// <summary>Nationality of the guest (ISO 3166-1 alpha-2 code).</summary>
    [JsonProperty("guest_nationality")]
    public string? GuestNationality { get; set; }

    /// <summary>Guest phone number.</summary>
    [JsonProperty("guest_phone")]
    public string? GuestPhone { get; set; }

    /// <summary>Indicates if late checkout was paid for.</summary>
    [JsonProperty("late_checkout")]
    public bool? LateCheckout { get; set; }

    /// <summary>Name of the accommodation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Accommodation amount excluding tax.</summary>
    [JsonProperty("pre_tax_amount")]
    public decimal? PreTaxAmount { get; set; }

    /// <summary>Hotel rating(s) (from various sources).</summary>
    [JsonProperty("ratings")]
    public List<PaymentIntentsCreateRequestAdditionalInfoOnlineTravelAgencyDataAccommodationsItemRatingsItem>? Ratings { get; set; }

    /// <summary>Type of room. For example <c>Presidential Suite</c>, <c>Single Room</c>, <c>Double Room</c>, <c>Suite</c>.</summary>
    [JsonProperty("room_type")]
    public string? RoomType { get; set; }

    /// <summary>Taxes and fees applied to the accommodation price.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>Type of accommodation. For example <c>Hotel</c>, <c>Hostel</c>, <c>Resort</c>, <c>Apartment</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

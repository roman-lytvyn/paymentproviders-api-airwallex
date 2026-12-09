using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoOnlineTicketAgencyDataEventsItem
{
    /// <summary>The location of the venue.</summary>
    [JsonProperty("arena_location")]
    public PaymentIntentsCreateRequestAdditionalInfoOnlineTicketAgencyDataEventsItemArenaLocation? ArenaLocation { get; set; }

    /// <summary>The name of the venue.</summary>
    [JsonProperty("arena_name")]
    public string? ArenaName { get; set; }

    /// <summary>The seat number of the venue.</summary>
    [JsonProperty("arena_seat_number")]
    public string? ArenaSeatNumber { get; set; }

    /// <summary>The name of the company arranging the event.</summary>
    [JsonProperty("company")]
    public string? Company { get; set; }

    /// <summary>The name of the customer.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>The title used before the customer’s name. One of mr, ms, and mrs.</summary>
    [JsonProperty("customer_title")]
    public string? CustomerTitle { get; set; }

    /// <summary>The event's end date and time in ISO 8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("ends_at")]
    public string? EndsAt { get; set; }

    /// <summary>The name of the event.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The event's start date and time in ISO 8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    [JsonProperty("starts_at")]
    public string? StartsAt { get; set; }

    /// <summary>The category or type of the event.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

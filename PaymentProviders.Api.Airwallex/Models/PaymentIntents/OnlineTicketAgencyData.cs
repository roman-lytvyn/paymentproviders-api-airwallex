using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The additional information for online ticket agency data.</summary>
public class OnlineTicketAgencyData
{
    /// <summary>The details of the event.</summary>
    [JsonProperty("events")]
    public List<EventInfo>? Events { get; set; }
}

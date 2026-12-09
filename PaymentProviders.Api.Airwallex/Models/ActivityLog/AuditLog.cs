using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AuditLog
{
    /// <summary>Account id.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Optional. Detail infos related to the event, differ for different action types.</summary>
    [JsonProperty("event_details")]
    public Dictionary<string, dynamic>? EventDetails { get; set; }

    /// <summary>Event timestamp, UTC timezone.</summary>
    [JsonProperty("event_time")]
    public string? EventTime { get; set; }

    /// <summary>Event type.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>An unique UUID id of the event.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Operator info of the user trigger the event.</summary>
    [JsonProperty("operator_info")]
    public ExternalUserInfo? OperatorInfo { get; set; }

    /// <summary>Session info of where and what device trigger the event.</summary>
    [JsonProperty("session_info")]
    public ExternalSessionInfo? SessionInfo { get; set; }
}

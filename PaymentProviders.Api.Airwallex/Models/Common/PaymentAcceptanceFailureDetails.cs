using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Failure details. Only applicable when status is FAILED.</summary>
public class PaymentAcceptanceFailureDetails
{
    /// <summary>The failure code returned by Airwallex.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Additional details that may include <c>original_response_code</c>, <c>original_response_message</c> from provider, and other contextual information such as card details, risk factors, etc. depending on the specific error code.</summary>
    [JsonProperty("details")]
    public Dictionary<string, dynamic>? Details { get; set; }

    /// <summary>The failure description.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>The unique identifier for tracing the failure.</summary>
    [JsonProperty("trace_id")]
    public string? TraceId { get; set; }
}

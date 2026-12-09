using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Verification failure reason. Only applicable when status is <c>REQUIRES_PAYMENT_METHOD</c> and <c>REQUIRES_CUSTOMER_ACTION</c>.</summary>
public class FailureReason
{
    /// <summary>The failure code returned by Airwallex.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The verification failure details.</summary>
    [JsonProperty("details")]
    public Dictionary<string, dynamic>? Details { get; set; }

    /// <summary>Consent verification failed. Please retry the consent verification or select a different payment method.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}

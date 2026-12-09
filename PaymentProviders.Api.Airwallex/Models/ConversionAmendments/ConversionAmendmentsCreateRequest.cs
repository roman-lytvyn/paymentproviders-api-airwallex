using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConversionAmendmentsCreateRequest
{
    /// <summary>Currency charged on the delta that arises with the amendment. Only the currencies from the original conversion are allowed. Default will be set to the non-fixed side of the original conversion.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("charge_currency")]
    public string? ChargeCurrency { get; set; }

    /// <summary>Unique identifier of the conversion to be amended.</summary>
    [JsonProperty("conversion_id")]
    public string? ConversionId { get; set; }

    /// <summary>Persisted client-supplied metadata. A metadata JSON object with a maximum of 10 key-value pairs (each key and value must be less than 255 characters).</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Client-generated idempotency key.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Defines the type of amendment to be created. Only <c>CANCEL</c> is supported.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AWXHostedFlow
{
    /// <summary>Unique identifier of the hosted flow instance.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The metadata set when creating the flow.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>The result of the flow execution, containing optional additional information for each flow action if status is <c>FINISHED</c>. It is usually empty.</summary>
    [JsonProperty("result")]
    public Dictionary<string, dynamic>? Result { get; set; }

    /// <summary>The <c>status</c> of the flow instance.</summary>
    /// <seealso cref="AWXHostedFlowStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The URL by which only users with Airwallex login credentials can enter the flow. For your own users, make sure to authorize the flow next. This link is unique to the connected <c>account_id</c> specified in the request and expires after 15 seconds.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

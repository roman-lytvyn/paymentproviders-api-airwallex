using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AuthorizedAWXHostedFlow
{
    /// <summary>This is a unique code embedded in url to authorize the user into the hosted flow. This code expires after 15 seconds.</summary>
    [JsonProperty("authorization_code")]
    public string? AuthorizationCode { get; set; }

    /// <summary>Unique identifier of the hosted flow instance.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that were specified in the request.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>The result of the flow execution, <c>null</c> if status is not <c>FINISHED</c>.</summary>
    [JsonProperty("result")]
    public Dictionary<string, dynamic>? Result { get; set; }

    /// <summary>The status of the flow instance.</summary>
    /// <seealso cref="AuthorizedAWXHostedFlowStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The URL by which your authorized user can enter the hosted flow. This link is unique to the connected account id specified in the request and expires after 15 seconds.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

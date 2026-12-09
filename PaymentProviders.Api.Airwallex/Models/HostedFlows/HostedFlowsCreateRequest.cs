using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class HostedFlowsCreateRequest
{
    /// <summary>Account unique identifier of the connected account for which the hosted flow instance is created.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>If set, the user will be redirected to this URL if an error occurs, with an extra query parameter <c>ahfi_id</c>.</summary>
    [JsonProperty("error_url")]
    public string? ErrorUrl { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the hosted flow.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>The user be redirected to this URL after finishing the flow, with an extra query parameter <c>ahfi_id</c>, this field is only required if Airwallex is hosting the experience.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Unique identifier of the template that the created flow instance will follow.</summary>
    [JsonProperty("template")]
    public string? Template { get; set; }
}

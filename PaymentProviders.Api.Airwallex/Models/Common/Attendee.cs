using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Attendee associated with an expense or reimbursement. Can be an internal employee or an external guest.</summary>
public class Attendee
{
    /// <summary>Indicates whether the attendee is external to the organization.</summary>
    [JsonProperty("external")]
    public bool? External { get; set; }

    /// <summary>Name of the attendee.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Email address of the attendee. Present only when <c>external</c> is <c>false</c>.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvitationLinksCreateRequestPrefilledFormdataItem
{
    /// <summary>the field name of pre filled form data.</summary>
    /// <seealso cref="InvitationLinksCreateRequestPrefilledFormdataItemField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The field value of pre-filled form data.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Whether the platform has verified the value.</summary>
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    /// <summary>Whether the user can edit the value.</summary>
    [JsonProperty("editable")]
    public bool? Editable { get; set; }
}

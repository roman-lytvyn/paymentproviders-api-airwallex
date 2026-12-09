using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Driver's license.</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondaryDriversLicense
{
    /// <summary>File id of the photo of the back of the document.</summary>
    [JsonProperty("back_file_id")]
    public string? BackFileId { get; set; }

    /// <summary>Document effective as of this date in YYYY-MM-DD format.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>Document expiry date in YYYY-MM-DD format.</summary>
    [JsonProperty("expire_at")]
    public string? ExpireAt { get; set; }

    /// <summary>File id of the photo of the front of the document.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>Gender listed on document.</summary>
    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>Name of state where the license is issued. Only applicable if relevant to selected country.</summary>
    [JsonProperty("issuing_state")]
    public string? IssuingState { get; set; }

    /// <summary>Driver's license number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Version listed on the document. Only applicable if relevant to selected country.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}

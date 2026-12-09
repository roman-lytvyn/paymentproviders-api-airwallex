using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Other government-issued unique identifier card.</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondaryPersonalId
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

    /// <summary>Document unique identifier number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }
}

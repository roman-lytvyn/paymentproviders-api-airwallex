using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Passport.</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentificationsSecondaryPassport
{
    /// <summary>Document effective as of this date in YYYY-MM-DD format.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>Document expiry date in YYYY-MM-DD format.</summary>
    [JsonProperty("expire_at")]
    public string? ExpireAt { get; set; }

    /// <summary>File id of the photo of the front of the document.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>First line of passport MRZ (machine-readable zone).</summary>
    [JsonProperty("mrz_line1")]
    public string? MrzLine1 { get; set; }

    /// <summary>Second line of passport MRZ (machine-readable zone).</summary>
    [JsonProperty("mrz_line2")]
    public string? MrzLine2 { get; set; }

    /// <summary>Passport number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }
}

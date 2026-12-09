using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Medicare card.</summary>
public class AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsSecondaryMedicareCard
{
    /// <summary>File id of the photo of the back of the document.</summary>
    [JsonProperty("back_file_id")]
    public string? BackFileId { get; set; }

    /// <summary>Medicare card number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Card color.</summary>
    /// <seealso cref="Color"/>
    [JsonProperty("color")]
    public string? Color { get; set; }

    /// <summary>Document effective as of this date in YYYY-MM-DD format.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>Document expiry date in YYYY-MM-DD format.</summary>
    [JsonProperty("expire_at")]
    public string? ExpireAt { get; set; }

    /// <summary>File id of the photo of the front of the document.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>Reference number listed on the document.</summary>
    [JsonProperty("reference_number")]
    public string? ReferenceNumber { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Response for <c>IDENTITY_DOCUMENT</c> type.</summary>
public class RequestsForInformationRespondRequestQuestionsItemAnswerIdentityDocument
{
    /// <summary>File id of the photo of the back of the document.</summary>
    [JsonProperty("back_file_id")]
    public string? BackFileId { get; set; }

    /// <summary>File id of the photo of the front of the document.</summary>
    [JsonProperty("front_file_id")]
    public string? FrontFileId { get; set; }

    /// <summary>Country issuing the document. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("issuing_country")]
    public string? IssuingCountry { get; set; }

    /// <summary>Identity number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of identity document. One of <c>DRIVING_LICENSE</c>,<c>PASSPORT</c>,<c>IDENTITY_CARD</c>,<c>MEDICARE_CARD</c>,<c>SSN</c>,<c>ITIN</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

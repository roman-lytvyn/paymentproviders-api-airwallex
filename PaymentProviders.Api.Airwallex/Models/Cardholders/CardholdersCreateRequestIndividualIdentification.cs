using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Identification of the individual cardholder. This object is optional and is only required if name screening fails or if Airwallex deem necessary for your integration.</summary>
public class CardholdersCreateRequestIndividualIdentification
{
    /// <summary>ISO country code of identification document.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The unique identifier for an image of the back of the given document. This can be retrieved by uploading a file to the file upload endpoint within the API.</summary>
    [JsonProperty("document_back_file_id")]
    public string? DocumentBackFileId { get; set; }

    /// <summary>The unique identifier for an image of the front of the given document. This can be retrieved by uploading a file to the file upload endpoint within the API.</summary>
    [JsonProperty("document_front_file_id")]
    public string? DocumentFrontFileId { get; set; }

    /// <summary>Expiry date of the identification document provided, in the format YYYY-MM-DD.</summary>
    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    /// <summary>Gender as specified on UK drivers license. Not required for other identification types.</summary>
    /// <seealso cref="CardholdersCreateRequestIndividualIdentificationGender"/>
    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>Document number. May be a license number or passport number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>State the document was issued in. Required only if type is DRIVERS_LICENSE and country is AU.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Type of identification being provided.</summary>
    /// <seealso cref="CardholdersCreateRequestIndividualIdentificationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

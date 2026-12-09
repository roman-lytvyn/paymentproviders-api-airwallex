using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Identification document. Required if mandate type is HK_FPS_DEBIT.</summary>
public class LinkedAccountsCreateRequestMandateIdentificationDocument
{
    /// <summary>Id Type.</summary>
    /// <seealso cref="LinkedAccountsCreateRequestMandateIdentificationDocumentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Id Value.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}

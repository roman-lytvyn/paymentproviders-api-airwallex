using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax unique identifier.</summary>
public class AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryTaxId
{
    /// <summary>Required (optional if a document file is provided for OCR processing). Tax unique identifier number (e.g., SSN or ITIN for US persons).</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Required. Tax unique identifier type.</summary>
    /// <seealso cref="AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryTaxIdType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

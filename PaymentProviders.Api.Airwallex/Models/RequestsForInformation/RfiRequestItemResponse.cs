using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Response to the question.</summary>
public class RfiRequestItemResponse
{
    /// <summary>Response for <c>ADDRESS</c> type.</summary>
    [JsonProperty("address")]
    public RfiAddress? Address { get; set; }

    /// <summary>Response for <c>ATTACHMENT</c> type.</summary>
    [JsonProperty("attachments")]
    public List<RfiFileId>? Attachments { get; set; }

    /// <summary>comment for this response.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>Response for <c>CONFIRMATION</c> type.</summary>
    [JsonProperty("confirmed")]
    public bool? Confirmed { get; set; }

    /// <summary>Response for <c>IDENTITY_DOCUMENT</c> type.</summary>
    [JsonProperty("identity_document")]
    public RfiIdentityDocument? IdentityDocument { get; set; }

    /// <summary>Response for <c>TEXT</c> type.</summary>
    [JsonProperty("text")]
    public string? Text { get; set; }

    /// <summary>The type of response to the question.</summary>
    /// <seealso cref="RfiRequestItemResponseType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

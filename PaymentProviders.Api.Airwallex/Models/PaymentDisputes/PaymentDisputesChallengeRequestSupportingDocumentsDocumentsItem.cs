using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentDisputesChallengeRequestSupportingDocumentsDocumentsItem
{
    /// <summary>Additional file descriptions or explanations.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>File unique identifiers of the documents.</summary>
    [JsonProperty("file_ids")]
    public List<string>? FileIds { get; set; }

    /// <summary>Type of the documents. Possible values: <c>PRIMARY</c>, <c>ORDER</c>, <c>CUSTOMER</c>, <c>OTHER</c>. - PRIMARY: The primary evidence depends on the challenge reason. - ORDER: Order related evidence. - CUSTOMER: Customer related evidence. - OTHER: Other supporting evidence.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

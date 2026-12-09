using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Reference to uploaded identification document.</summary>
public class IndividualDocuments
{
    /// <summary>Identity files for individual accounts.</summary>
    [JsonProperty("individual_documents")]
    public List<IndividualAttachment>? IndividualDocumentsValue { get; set; }
}

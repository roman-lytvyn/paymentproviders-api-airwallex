using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedRequestsForInformationCreateRfiRequestQuestionsItem
{
    /// <summary>Custom title for a newly created question, keyed by language code. Supported languages are <c>en</c>, <c>zh</c>, <c>fr</c>, and <c>vi</c>. If <c>title</c> is provided, <c>en</c> is required. Omitted languages retain their simulated defaults, while supplied languages beyond the built-in <c>en</c> and <c>zh</c> defaults are added. Ignored for questions that reuse an existing question by <c>id</c>. For questions rendered as structured forms (<c>ADDRESS</c>, <c>IDENTITY_DOCUMENT</c>, <c>LIVENESS</c>), the title is stored but the form's field label is displayed instead. Each value must be no more than 200 characters.</summary>
    [JsonProperty("title")]
    public SimulatedRequestsForInformationCreateRfiRequestQuestionsItemTitle? Title { get; set; }

    /// <summary>Custom description for a newly created question, keyed by language code. Supported languages are <c>en</c>, <c>zh</c>, <c>fr</c>, and <c>vi</c>. If <c>description</c> is provided, <c>en</c> is required. Same per-language fallback as <c>title</c>. Ignored for questions that reuse an existing question by <c>id</c>. Each value must be no more than 2000 characters.</summary>
    [JsonProperty("description")]
    public SimulatedRequestsForInformationCreateRfiRequestQuestionsItemDescription? Description { get; set; }

    /// <summary>Expected response to the question.</summary>
    [JsonProperty("answer")]
    public SimulatedRequestsForInformationCreateRfiRequestQuestionsItemAnswer? Answer { get; set; }

    /// <summary>In the case where a question is linked to a specific source (such as a cardholder) then the source should be specified.</summary>
    [JsonProperty("sources")]
    public List<SimulatedRequestsForInformationCreateRfiRequestQuestionsItemSourcesItem>? Sources { get; set; }
}

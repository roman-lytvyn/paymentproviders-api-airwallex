using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Custom title for a newly created question, keyed by language code. Supported languages are <c>en</c>, <c>zh</c>, <c>fr</c>, and <c>vi</c>. If <c>title</c> is provided, <c>en</c> is required. Omitted languages retain their simulated defaults, while supplied languages beyond the built-in <c>en</c> and <c>zh</c> defaults are added. Ignored for questions that reuse an existing question by <c>id</c>. For questions rendered as structured forms (<c>ADDRESS</c>, <c>IDENTITY_DOCUMENT</c>, <c>LIVENESS</c>), the title is stored but the form's field label is displayed instead. Each value must be no more than 200 characters.</summary>
public class SimulatedRequestsForInformationCreateRfiRequestQuestionsItemTitle
{
    /// <summary>Title in English. Required when <c>title</c> is provided.</summary>
    [JsonProperty("en")]
    public string? En { get; set; }

    /// <summary>Title in Chinese.</summary>
    [JsonProperty("zh")]
    public string? Zh { get; set; }

    /// <summary>Title in French.</summary>
    [JsonProperty("fr")]
    public string? Fr { get; set; }

    /// <summary>Title in Vietnamese.</summary>
    [JsonProperty("vi")]
    public string? Vi { get; set; }
}

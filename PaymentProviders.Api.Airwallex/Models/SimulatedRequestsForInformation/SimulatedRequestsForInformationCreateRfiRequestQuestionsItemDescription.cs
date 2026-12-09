using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Custom description for a newly created question, keyed by language code. Supported languages are <c>en</c>, <c>zh</c>, <c>fr</c>, and <c>vi</c>. If <c>description</c> is provided, <c>en</c> is required. Same per-language fallback as <c>title</c>. Ignored for questions that reuse an existing question by <c>id</c>. Each value must be no more than 2000 characters.</summary>
public class SimulatedRequestsForInformationCreateRfiRequestQuestionsItemDescription
{
    /// <summary>Description in English. Required when <c>description</c> is provided.</summary>
    [JsonProperty("en")]
    public string? En { get; set; }

    /// <summary>Description in Chinese.</summary>
    [JsonProperty("zh")]
    public string? Zh { get; set; }

    /// <summary>Description in French.</summary>
    [JsonProperty("fr")]
    public string? Fr { get; set; }

    /// <summary>Description in Vietnamese.</summary>
    [JsonProperty("vi")]
    public string? Vi { get; set; }
}

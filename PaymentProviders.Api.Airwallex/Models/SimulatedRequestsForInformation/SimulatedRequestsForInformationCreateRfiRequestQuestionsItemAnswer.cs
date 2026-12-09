using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Expected response to the question.</summary>
public class SimulatedRequestsForInformationCreateRfiRequestQuestionsItemAnswer
{
    /// <summary>The expected type of response to the question.</summary>
    /// <seealso cref="SimulatedRequestsForInformationCreateRfiRequestQuestionsItemAnswerType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

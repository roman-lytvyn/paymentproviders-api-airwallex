using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Expected response to the question, this is required if id is not passed.</summary>
public class SimulatedRequestsForInformationFollowupRequestQuestionsItemAnswer
{
    /// <summary>The expected type of response to the question.</summary>
    /// <seealso cref="SimulatedRequestsForInformationFollowupRequestQuestionsItemAnswerType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

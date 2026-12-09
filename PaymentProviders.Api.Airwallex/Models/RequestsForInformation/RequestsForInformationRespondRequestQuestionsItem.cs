using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RequestsForInformationRespondRequestQuestionsItem
{
    /// <summary>Response to the question.</summary>
    [JsonProperty("answer")]
    public RequestsForInformationRespondRequestQuestionsItemAnswer? Answer { get; set; }

    /// <summary>Unique identifier for the question.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}

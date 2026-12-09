using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RequestsForInformationRespondRequest
{
    /// <summary>List of questions.</summary>
    [JsonProperty("questions")]
    public List<RequestsForInformationRespondRequestQuestionsItem>? Questions { get; set; }
}

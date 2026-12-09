using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedRequestsForInformationFollowupRequest
{
    /// <summary>The questions in this RFI. You can refer to an existing question by its unique identifier, or append new questions by specifying the expected response type.</summary>
    [JsonProperty("questions")]
    public List<SimulatedRequestsForInformationFollowupRequestQuestionsItem>? Questions { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedRequestsForInformationCreateRfiRequest
{
    /// <summary>The questions in this RFI.</summary>
    [JsonProperty("questions")]
    public List<SimulatedRequestsForInformationCreateRfiRequestQuestionsItem>? Questions { get; set; }

    /// <summary>The type of RFI. Currently supports <c>KYC</c>, <c>KYC_ONGOING</c>, <c>CARDHOLDER</c>, <c>TRANSACTION</c>, <c>PAYMENT_ENABLEMENT</c> and <c>MERCHANT_RISK</c> types.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

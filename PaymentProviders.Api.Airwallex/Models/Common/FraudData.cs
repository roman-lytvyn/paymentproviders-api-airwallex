using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Fraud data.</summary>
public class FraudData
{
    /// <summary>Fraud action.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>Post-authorization fraud check data.</summary>
    [JsonProperty("post_authorization_check")]
    public FraudDataDetail? PostAuthorizationCheck { get; set; }

    /// <summary>Risk factors.</summary>
    [JsonProperty("risk_factors")]
    public List<RiskFactor>? RiskFactors { get; set; }

    /// <summary>Fraud score.</summary>
    [JsonProperty("score")]
    public string? Score { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Risk details provides a comprehensive overview of the risk evaluation for a card transaction, including identified risk factors, actions taken by the risk engine, and the outcome of the 3D Secure authentication process. It encapsulates key elements that assess the potential threat level, safeguard the transaction, and ensure the cardholder’s identity is verified. N.b. this information will only be available for transactions on or after 1st Sept 2024.</summary>
public class NonPciRiskDetails
{
    /// <summary>Risk actions performed for a card transaction, triggered by rules in our risk engine.</summary>
    [JsonProperty("risk_actions_performed")]
    public List<string>? RiskActionsPerformed { get; set; }

    /// <summary>Risk factors are conditions or variables that increase the likelihood of fraud or financial irregularities, assessed by our risk management system to determine the threat level of a transaction.</summary>
    [JsonProperty("risk_factors")]
    public List<string>? RiskFactors { get; set; }

    /// <summary>The outcome of a 3D Secure authentication process, which verifies the identity of a cardholder during an online purchase. Can be one of: <c>ATTEMPTED</c>, <c>AUTHENTICATED</c>, <c>FAILED</c>, <c>NOT_APPLICABLE</c>, <c>NOT_REQUESTED</c>. Learn more about 3D Secure.</summary>
    [JsonProperty("three_dsecure_outcome")]
    public string? ThreeDsecureOutcome { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Risk Control Options.</summary>
public class PaymentConsentsVerifyRequestRiskControlOptions
{
    /// <summary>Set it to <c>true</c> if you want to skip fraud processing. Please contact your account manager to enable the feature to take effect. Defaults to <c>false</c>.</summary>
    [JsonProperty("skip_risk_processing")]
    public bool? SkipRiskProcessing { get; set; }

    /// <summary>Set it to 'true' if you want to use TRA exemption when create payment intent, only applicable when you skip risk processing.</summary>
    [JsonProperty("tra_applicable")]
    public bool? TraApplicable { get; set; }
}

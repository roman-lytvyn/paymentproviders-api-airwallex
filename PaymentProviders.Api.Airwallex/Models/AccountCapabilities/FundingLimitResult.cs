using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FundingLimitResult
{
    /// <summary>The remaining limit of direct debit schemas, possible keys are SAME_DAY_ACH, NEXT_DAY_ACH, FEDWIRE, BECS, NPP, BACS, SEPA, FPS, FAST, GIRO, BECS, EFT.</summary>
    [JsonProperty("availables")]
    public Dictionary<string, decimal>? Availables { get; set; }

    /// <summary>Currency of the limit, it's the applied one, or default as per your owning entity.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>the timestamp at which the customer's funding limit becomes effective.</summary>
    [JsonProperty("effective_at")]
    public string? EffectiveAt { get; set; }

    /// <summary>The upper limit.</summary>
    [JsonProperty("limit")]
    public decimal? Limit { get; set; }

    /// <summary>the settlement method or clearing system.</summary>
    [JsonProperty("mandate_type")]
    public string? MandateType { get; set; }

    /// <summary>The under evaluating limit.</summary>
    [JsonProperty("requested_limit")]
    public decimal? RequestedLimit { get; set; }

    /// <summary>Current setting status.</summary>
    /// <seealso cref="FundingLimitResultStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Deposit type, possible values are DIRECT_DEBIT, FASTER_DIRECT_DEBIT.</summary>
    /// <seealso cref="FundingLimitResultType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Last update time.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

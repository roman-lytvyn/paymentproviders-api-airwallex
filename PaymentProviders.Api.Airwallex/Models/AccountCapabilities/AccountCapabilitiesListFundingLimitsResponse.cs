using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountCapabilitiesListFundingLimitsResponse
{
    /// <summary>A flag which identifies whether there are more results.</summary>
    [JsonProperty("has_more")]
    public bool? HasMore { get; set; }

    /// <summary>Paged results.</summary>
    [JsonProperty("items")]
    public List<FundingLimitResult>? Items { get; set; }
}

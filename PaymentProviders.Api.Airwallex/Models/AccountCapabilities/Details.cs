using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of this capability.</summary>
public class Details
{
    /// <summary>Specific codes that indicate the reason a capability is disabled. For more information on the codes related to payment method capabilities, refer to this page.</summary>
    [JsonProperty("reason_codes")]
    public List<string>? ReasonCodes { get; set; }

    /// <summary>The MCC applied by default for this payment method; the first of <c>mcc_candidates</c>. Only present for <c>payments_*</c> capabilities once an MCC has been assigned.</summary>
    [JsonProperty("mcc")]
    public string? Mcc { get; set; }

    /// <summary>The approved MCCs for this payment method. The first equals <c>mcc</c>; the rest are alternates with no priority order. Only present for <c>payments_*</c> capabilities once an MCC has been assigned.</summary>
    [JsonProperty("mcc_candidates")]
    public List<string>? MccCandidates { get; set; }
}

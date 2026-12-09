using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccount
{
    /// <summary>Australia bank information.</summary>
    [JsonProperty("au_bank")]
    public AUBank? AuBank { get; set; }

    /// <summary>Australia NPP PayID information.</summary>
    [JsonProperty("au_payid")]
    public AUPayid? AuPayid { get; set; }

    /// <summary>Canada bank information.</summary>
    [JsonProperty("ca_bank")]
    public CABank? CaBank { get; set; }

    /// <summary>Capabilities of the Linked Account.</summary>
    [JsonProperty("capabilities")]
    public LinkedAccountCapability? Capabilities { get; set; }

    /// <summary>Europe bank information.</summary>
    [JsonProperty("eu_bank")]
    public EUBank? EuBank { get; set; }

    /// <summary>Empty unless the Linked Account is in a failure status (<c>REQUIRES_ACTION</c>, <c>FAILED</c>).</summary>
    [JsonProperty("failure_details")]
    public LAFailureDetails? FailureDetails { get; set; }

    /// <summary>Great Britain bank information.</summary>
    [JsonProperty("gb_bank")]
    public GBBank? GbBank { get; set; }

    /// <summary>Hong Kong bank information.</summary>
    [JsonProperty("hk_bank")]
    public HKBank? HkBank { get; set; }

    /// <summary>A unique identifier of this Linked Account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Details of the next action to be taken to activate the Linked Account. For all statuses other than REQUIRES_ACTION, will return as null.</summary>
    [JsonProperty("next_action")]
    public CoreResourcesNextAction? NextAction { get; set; }

    /// <summary>New Zealand bank information.</summary>
    [JsonProperty("nz_bank")]
    public NZBank? NzBank { get; set; }

    /// <summary>Explanation for the status of the Linked Account. If there are no additional details, we will return null.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Singapore bank information.</summary>
    [JsonProperty("sg_bank")]
    public SGBank? SgBank { get; set; }

    /// <summary>The status of the Linked Account.</summary>
    /// <seealso cref="LinkedAccountStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>A list of currencies supported by this Linked Account.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("supported_currencies")]
    public List<string>? SupportedCurrencies { get; set; }

    /// <summary>Type of Linked Account.</summary>
    /// <seealso cref="LinkedAccountType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>United States bank information.</summary>
    [JsonProperty("us_bank")]
    public USBank? UsBank { get; set; }
}

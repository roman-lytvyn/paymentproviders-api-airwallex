using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SettlementIntent
{
    /// <summary>Unique identifiers of the deposits that should be associated with this PSP settlement intent. If present, these will be used instead of the <c>settlement_reference</c> field to associate deposits with this intent.</summary>
    [JsonProperty("associate_by_deposit_ids")]
    public List<string>? AssociateByDepositIds { get; set; }

    /// <summary>Unique identifiers of the deposits currently associated with this PSP settlement intent. If <c>associate_by_deposit_ids</c> is not empty, then these have been associated based on that list. Otherwise, they are associated by reference.</summary>
    [JsonProperty("associated_deposit_ids")]
    public List<string>? AssociatedDepositIds { get; set; }

    /// <summary>The time this PSP settlement intent was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) specified in the request.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Expected date on which these funds will be deposited by the PSP into the global account, in <c>YYYY-MM-DD</c> format in the UTC timezone.</summary>
    [JsonProperty("expected_settlement_date")]
    public string? ExpectedSettlementDate { get; set; }

    /// <summary>The unique identifier of the global account in which this settlement will be deposited.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>Unique identifier for the PSP settlement intent.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the PSP settlement intent.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request identifier specified in the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Further actions required in order to proceed with this settlement intent.</summary>
    [JsonProperty("requirements")]
    public SettlementIntentRequirements? Requirements { get; set; }

    /// <summary>The reference value expected to be included by the PSP in its PSP settlement deposit.</summary>
    [JsonProperty("settlement_reference")]
    public string? SettlementReference { get; set; }

    /// <summary>Status of the PSP settlement intent. One of: <c>NEW</c>, <c>SUBMITTED</c>, <c>ACTION_REQUIRED</c>, <c>MATCHED</c>, <c>SETTLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}

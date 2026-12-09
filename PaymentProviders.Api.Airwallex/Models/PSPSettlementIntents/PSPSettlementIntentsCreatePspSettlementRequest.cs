using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PSPSettlementIntentsCreatePspSettlementRequest
{
    /// <summary>Unique identifiers of the deposits associated with this PSP settlement intent. If present, these will be used instead of the <c>settlement_reference</c> field to associate deposits with this intent.</summary>
    [JsonProperty("associate_by_deposit_ids")]
    public List<string>? AssociateByDepositIds { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) of this PSP settlement intent.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Expected date on which these funds will be deposited by the PSP into the global account, in <c>YYYY-MM-DD</c> format in the UTC timezone.</summary>
    [JsonProperty("expected_settlement_date")]
    public string? ExpectedSettlementDate { get; set; }

    /// <summary>Global account unique identifier that will accept the deposit for this PSP settlement intent.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this PSP settlement intent. This can be useful for storing additional information about it in a structured format.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique request identifier. Max length 50 characters.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The PSP settlement reference field refers to the reference attached by the pay-in PSP when sending the deposit to Airwallex. The pay-in PSP typically also includes this reference in settlement reports. Airwallex uses this field to match the PSP settlement splits you have created with funds received from the PSP. Min length 5 characters. Max length 255 characters.</summary>
    [JsonProperty("settlement_reference")]
    public string? SettlementReference { get; set; }
}

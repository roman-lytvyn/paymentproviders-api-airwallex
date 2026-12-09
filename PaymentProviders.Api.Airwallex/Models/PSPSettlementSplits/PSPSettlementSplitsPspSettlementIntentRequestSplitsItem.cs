using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PSPSettlementSplitsPspSettlementIntentRequestSplitsItem
{
    /// <summary>Amount of the PSP settlement split, representing how much to disburse to the account. Must always be positive.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>A value you select to identify this split, must be unique per PSP settlement intent, max length 40 symbols.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>Settlement type of the split, One of <c>CREDIT</c> or <c>DEBIT</c>.</summary>
    [JsonProperty("settlement_type")]
    public string? SettlementType { get; set; }

    /// <summary>The Airwallex account receiving the credit or paying the debit.</summary>
    [JsonProperty("target_account_id")]
    public string? TargetAccountId { get; set; }
}

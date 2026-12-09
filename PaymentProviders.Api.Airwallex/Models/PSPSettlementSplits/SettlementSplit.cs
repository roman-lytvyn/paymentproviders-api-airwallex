using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SettlementSplit
{
    /// <summary>Amount of the transfer in <c>currency</c> specified in the request.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>The time this PSP settlement split was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier for the PSP settlement split.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>settlement type of the split, could be either <c>CREDIT</c> or <c>DEBIT</c>.</summary>
    [JsonProperty("settlement_type")]
    public string? SettlementType { get; set; }

    /// <summary>Status of the PSP settlement split. One of: <c>NEW</c>, <c>MATCHED</c>, <c>CANCELLED</c>, <c>PENDING</c>,<c>FAILED</c>,<c>SETTLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Airwallex target account unique identifier specified in the request.</summary>
    [JsonProperty("target_account_id")]
    public string? TargetAccountId { get; set; }
}

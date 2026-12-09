using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Program Spending Account.</summary>
public class ProgramSpendingAccount
{
    /// <summary>Unique identifier of the Connected Account that the spending account is linked to.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>The time the spending account was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier of the funding source. Use this identifier to link a card to the program's spending account. Refer to Create a Card.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>Unique identifier of the program spending account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Per-currency balances when <c>limit_policy</c> is <c>ENFORCED</c>; <c>null</c> when <c>limit_policy</c> is <c>BYPASSED</c>.</summary>
    [JsonProperty("limit_balances")]
    public List<ProgramSpendingAccountLimitBalance>? LimitBalances { get; set; }

    /// <summary>Policy controlling whether local spending limits are enforced.</summary>
    /// <seealso cref="ProgramSpendingAccountLimitPolicy"/>
    [JsonProperty("limit_policy")]
    public string? LimitPolicy { get; set; }

    /// <summary>Status of the spending account, either <c>ACTIVE</c> or <c>INACTIVE</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time the spending account was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

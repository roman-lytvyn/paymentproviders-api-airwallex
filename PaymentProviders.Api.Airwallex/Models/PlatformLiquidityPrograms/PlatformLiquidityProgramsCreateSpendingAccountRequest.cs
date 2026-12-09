using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Request to create a program spending account.</summary>
public class PlatformLiquidityProgramsCreateSpendingAccountRequest
{
    /// <summary>Unique identifier of the Connected Account that the spending account is linked to.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }
}

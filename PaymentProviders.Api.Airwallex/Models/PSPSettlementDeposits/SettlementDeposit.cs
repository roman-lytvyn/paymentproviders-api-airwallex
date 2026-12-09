using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SettlementDeposit
{
    /// <summary>Amount of the PSP settlement deposit.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) of the PSP settlement deposit.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The unique identifier of the deposit associated with this PSP settlement deposit.</summary>
    [JsonProperty("deposit_id")]
    public string? DepositId { get; set; }

    /// <summary>The time this deposit was created.</summary>
    [JsonProperty("deposited_at")]
    public string? DepositedAt { get; set; }

    /// <summary>The unique identifier of the global account to which the funds were sent.</summary>
    [JsonProperty("global_account_id")]
    public string? GlobalAccountId { get; set; }

    /// <summary>Holding account unique identifier into which the funds were deposited.</summary>
    [JsonProperty("holding_account_id")]
    public string? HoldingAccountId { get; set; }

    /// <summary>The Payer provided along with the deposit.</summary>
    [JsonProperty("payer")]
    public EmbeddedFinancePayer? Payer { get; set; }

    /// <summary>The unique identifier of the PSP settlement intent, if any, associated with this PSP settlement deposit.</summary>
    [JsonProperty("psp_settlement_intent_id")]
    public string? PspSettlementIntentId { get; set; }

    /// <summary>Reference provided along with the deposit, which will be used to associate this PSP settlement deposit with PSP settlement splits.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Further actions required in order to proceed with this PSP settlement deposit.</summary>
    [JsonProperty("requirements")]
    public SettlementDepositRequirements? Requirements { get; set; }

    /// <summary>Status of the PSP settlement deposit. One of: <c>NEW</c>, <c>ACTION_REQUIRED</c>, <c>MATCHED</c>, <c>SETTLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}

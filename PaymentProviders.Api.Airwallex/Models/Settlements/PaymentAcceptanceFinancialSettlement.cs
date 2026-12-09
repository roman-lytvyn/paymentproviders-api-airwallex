using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentAcceptanceFinancialSettlement
{
    /// <summary>Settlement amount Airwallex pays to the merchant.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The time this settlement was created at.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of the settlement.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The time when the settlement will be settled at.</summary>
    [JsonProperty("estimated_settled_at")]
    public string? EstimatedSettledAt { get; set; }

    /// <summary>Fee of the settlement.</summary>
    [JsonProperty("fee")]
    public decimal? Fee { get; set; }

    /// <summary>ID of the settlement.</summary>
    [JsonProperty("settlement_id")]
    public string? SettlementId { get; set; }

    /// <summary>The time this settlement was settled at.</summary>
    [JsonProperty("settled_at")]
    public string? SettledAt { get; set; }

    /// <summary>One of <c>PENDING</c>, <c>SETTLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}

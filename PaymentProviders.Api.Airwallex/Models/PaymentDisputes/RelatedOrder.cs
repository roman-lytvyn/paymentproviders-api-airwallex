using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RelatedOrder
{
    /// <summary>The captured amount of the Payment Intent.</summary>
    [JsonProperty("captured_amount")]
    public decimal? CapturedAmount { get; set; }

    /// <summary>The creation time of the Payment Intent.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The payment amount currency of the Payment Intent.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Whether the Payment Intent is disputed.</summary>
    [JsonProperty("disputed")]
    public bool? Disputed { get; set; }

    /// <summary>Whether the Payment Intent is fraudulent.</summary>
    [JsonProperty("fraudulent")]
    public bool? Fraudulent { get; set; }

    /// <summary>Matching details between the dispute and the related order.</summary>
    [JsonProperty("match_results")]
    public MatchResults? MatchResults { get; set; }

    /// <summary>The merchant order unique identifier of the Payment Intent.</summary>
    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    /// <summary>Payment Intent unique identifier.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>The refunded amount of the Payment Intent.</summary>
    [JsonProperty("refunded_amount")]
    public decimal? RefundedAmount { get; set; }
}

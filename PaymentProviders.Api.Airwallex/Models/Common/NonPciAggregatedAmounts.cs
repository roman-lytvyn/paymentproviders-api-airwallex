using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Aggregated amounts in the card's billing currency (the currency of the cardholder's wallet). Includes totals for authorized, debited, credited, pending, and other states.</summary>
public class NonPciAggregatedAmounts
{
    /// <summary>Three-letter ISO 4217 currency code for all amounts in this object.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Total amount authorized (funds reserved in the wallet).</summary>
    [JsonProperty("total_authorized")]
    public decimal? TotalAuthorized { get; set; }

    /// <summary>Total amount credited (funds returned to the wallet, e.g., refunds).</summary>
    [JsonProperty("total_credited")]
    public decimal? TotalCredited { get; set; }

    /// <summary>Total amount debited (funds moved out of the wallet after clearing).</summary>
    [JsonProperty("total_debited")]
    public decimal? TotalDebited { get; set; }

    /// <summary>Total amount declined (transaction amounts that were rejected).</summary>
    [JsonProperty("total_declined")]
    public decimal? TotalDeclined { get; set; }

    /// <summary>Total amount expired (authorized amounts that were never captured and have been released).</summary>
    [JsonProperty("total_expired")]
    public decimal? TotalExpired { get; set; }

    /// <summary>Total amount still pending (outstanding authorized amount not yet cleared, reversed, or expired).</summary>
    [JsonProperty("total_pending")]
    public decimal? TotalPending { get; set; }

    /// <summary>Total amount reversed (authorized amounts that were cancelled and released).</summary>
    [JsonProperty("total_reversed")]
    public decimal? TotalReversed { get; set; }
}

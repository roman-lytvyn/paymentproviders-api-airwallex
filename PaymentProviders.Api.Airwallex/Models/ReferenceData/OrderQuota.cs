using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class OrderQuota
{
    /// <summary>Available order amount of the account.</summary>
    [JsonProperty("available_order_amount")]
    public decimal? AvailableOrderAmount { get; set; }

    /// <summary>Currency of the account order amount.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>history order amount of the account.</summary>
    [JsonProperty("history_order_amount")]
    public decimal? HistoryOrderAmount { get; set; }
}

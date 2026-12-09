using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ExpiringQuota
{
    /// <summary>Currency of the account order amount.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Expired date for this these order amount.</summary>
    [JsonProperty("expire_by")]
    public string? ExpireBy { get; set; }

    /// <summary>Expiring available order amount of the account.</summary>
    [JsonProperty("expiring_order_amount")]
    public decimal? ExpiringOrderAmount { get; set; }
}

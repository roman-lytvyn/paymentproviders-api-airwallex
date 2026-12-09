using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The sales summary of this seller during the last period.</summary>
public class PaymentIntentsCreateRequestOrderSellersItemAdditionalInfoSalesSummary
{
    /// <summary>The currency of sales amount.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The period of this sales summary. Default to 12M (last 12 months).</summary>
    [JsonProperty("period")]
    public string? Period { get; set; }

    /// <summary>The volume of sales completed by the seller in the last period.</summary>
    [JsonProperty("sales_amount")]
    public decimal? SalesAmount { get; set; }

    /// <summary>The number of sales completed by the seller in the last period.</summary>
    [JsonProperty("sales_count")]
    public long? SalesCount { get; set; }
}

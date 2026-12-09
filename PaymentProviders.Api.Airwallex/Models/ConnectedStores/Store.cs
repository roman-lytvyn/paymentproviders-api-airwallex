using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Store
{
    /// <summary>The default currency of the store is in three-letter ISO 4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("default_currency")]
    public string? DefaultCurrency { get; set; }

    /// <summary>The unique identifier of the store.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The unique identifier or brand name of the store on the commerce platform.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The commerce platform of the store. One of <c>AMAZON</c>, <c>EBAY</c>, <c>SHOPIFY</c>, <c>SHOPEE</c>, <c>FNAC</c>, <c>LAZADA</c>, <c>WOO_COMMERCE</c>, <c>SHOPLAZZA</c>, <c>MAGENTO</c>.</summary>
    [JsonProperty("platform")]
    public string? Platform { get; set; }

    /// <summary>The seller unique identifier on the commerce platform.</summary>
    [JsonProperty("platform_seller_id")]
    public string? PlatformSellerId { get; set; }

    /// <seealso cref="StoreStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The URL of the commerce store.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

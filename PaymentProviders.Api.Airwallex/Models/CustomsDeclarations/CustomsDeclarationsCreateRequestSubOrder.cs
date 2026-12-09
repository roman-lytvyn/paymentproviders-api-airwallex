using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Suborder info, required when there are split orders.</summary>
public class CustomsDeclarationsCreateRequestSubOrder
{
    /// <summary>The total amount of your sub_order, shipping fee shall be included, unit is Yuan. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Currency for the suborder, only CNY supported now.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Suborder number in merchant system. Maximum length is 128.</summary>
    [JsonProperty("order_number")]
    public string? OrderNumber { get; set; }

    /// <summary>The unique transaction identifier assigned by the provider for your sub_order. Please use this field as the provider transaction no. for your order information/shipment information’s declaration. Example of our providers: Cards, WeChat, Alipay etc.</summary>
    [JsonProperty("provider_order_id")]
    public string? ProviderOrderId { get; set; }

    /// <summary>Suborder transport fee, unit is Yuan.</summary>
    [JsonProperty("shipping_fee")]
    public decimal? ShippingFee { get; set; }
}

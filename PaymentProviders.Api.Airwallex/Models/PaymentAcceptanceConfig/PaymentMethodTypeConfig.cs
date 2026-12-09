using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentMethodTypeConfig
{
    /// <summary>Indicate whether the payment method type is active.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>The supported flows for the payment method type and the transaction mode. One of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("flows")]
    public List<string>? Flows { get; set; }

    /// <summary>The type of payment method. Can be <c>card</c>, <c>wechatpay</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>kakaopay</c>, <c>tng</c>, <c>truemoney</c>, <c>dana</c>, <c>gcash</c>, etc.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The supported transaction currencies for the payment method type and the transaction mode.</summary>
    [JsonProperty("transaction_currencies")]
    public List<string>? TransactionCurrencies { get; set; }

    /// <summary>Indicate in which mode you trigger transactions with the payment method type. One of <c>oneoff</c>, <c>recurring</c>.</summary>
    [JsonProperty("transaction_mode")]
    public string? TransactionMode { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Next action for merchant.</summary>
public class PaymentAcceptanceNextAction
{
    /// <summary>The content type of the request when <c>method</c> is <c>POST</c>. If not provided, the content type should be <c>application/json</c>.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>The additional data that can be used to complete this action.</summary>
    [JsonProperty("data")]
    public Dictionary<string, dynamic>? Data { get; set; }

    /// <summary>The DCC data that can be used to complete this action.</summary>
    [JsonProperty("dcc_data")]
    public DccData? DccData { get; set; }

    /// <summary>Fallback url to redirect the shopper to the web page if the redirection to the app fails. Returned only if the flow is <c>mobile_app</c>.</summary>
    [JsonProperty("fallback_url")]
    public string? FallbackUrl { get; set; }

    /// <summary>The redirect method if the action type is <c>redirect</c>. One of <c>GET</c>, <c>POST</c>.</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Android package name. Returned only if the flow is <c>mobile_app</c> and the os_type is <c>android</c>.</summary>
    [JsonProperty("package_name")]
    public string? PackageName { get; set; }

    /// <summary>QR Code text representation if the action type is <c>render_qrcode</c>, only applicable to <c>wechatpay</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>kakaopay</c>, <c>gcash</c>, <c>tng</c>, <c>truemoney</c>, <c>rabbit_line_pay</c>, <c>fps</c>.</summary>
    [JsonProperty("qrcode")]
    public string? Qrcode { get; set; }

    /// <summary>Type of next action. One of <c>render_qrcode</c>, <c>call_sdk</c>, <c>redirect</c>, <c>redirect_iframe</c>, <c>request_pin</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The redirect url.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

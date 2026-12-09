using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Next action for merchant.</summary>
public class PaymentConsentNextAction
{
    /// <summary>The content type of the request when <c>method</c> is <c>POST</c>. If not provided, the content type should be <c>application/json</c>.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>The additional data that can be used to complete this action.</summary>
    [JsonProperty("data")]
    public Dictionary<string, dynamic>? Data { get; set; }

    /// <summary>Email address to send the Micro Deposit verification link. Appears if type is <c>notify_micro_deposits</c>.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Fallback url to redirect the shopper to the web page if the redirection to the app fails. Returned only if the flow is <c>mobile_app</c>.</summary>
    [JsonProperty("fallback_url")]
    public string? FallbackUrl { get; set; }

    /// <summary>The redirect method if the action type is <c>redirect</c>. One of <c>GET</c>, <c>POST</c>.</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Number of funds that will be deposited into shopper account. Appears if type is <c>notify_micro_deposits</c>.</summary>
    [JsonProperty("micro_deposit_count")]
    public long? MicroDepositCount { get; set; }

    /// <summary>Android package name. Returned only if the flow is <c>mobile_app</c> and the os_type is <c>android</c>.</summary>
    [JsonProperty("package_name")]
    public string? PackageName { get; set; }

    /// <summary>QR Code text representation if the action type is <c>redirect</c>, only applicable to <c>wechatpay</c>.</summary>
    [JsonProperty("qrcode")]
    public string? Qrcode { get; set; }

    /// <summary>the remaining attempts to verify micro_deposit or retry micro_debit.</summary>
    [JsonProperty("remaining_attempts")]
    public long? RemainingAttempts { get; set; }

    /// <summary>Stage of the request flow.</summary>
    [JsonProperty("stage")]
    public string? Stage { get; set; }

    /// <summary>Type of next action can be either <c>redirect</c>, <c>redirect_iframe</c>, <c>notify_micro_deposits</c> or <c>retry_micro_debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The redirect url.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}

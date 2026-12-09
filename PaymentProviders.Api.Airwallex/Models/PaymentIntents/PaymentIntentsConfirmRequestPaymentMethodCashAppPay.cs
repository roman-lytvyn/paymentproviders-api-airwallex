using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>cash app pay information. This must be provided if <c>type</c> is set to <c>cash_app_pay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCashAppPay
{
    /// <summary>The specific Cash App Pay flow to use. Only <c>qrcode</c>, <c>mobile_web</c> and <c>mobile_app</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>FPS information. This must be provided if <c>type</c> is set to <c>fps</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodFps
{
    /// <summary>The specific FPS flow to use. Currently only support <c>qrcode</c>.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }
}

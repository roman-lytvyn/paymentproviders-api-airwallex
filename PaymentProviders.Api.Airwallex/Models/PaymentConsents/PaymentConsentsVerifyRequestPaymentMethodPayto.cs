using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payto information.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodPayto
{
    [JsonProperty("bsb")]
    public PaymentConsentsVerifyRequestPaymentMethodPaytoBsb? Bsb { get; set; }

    [JsonProperty("pay_id")]
    public PaymentConsentsVerifyRequestPaymentMethodPaytoPayId? PayId { get; set; }
}

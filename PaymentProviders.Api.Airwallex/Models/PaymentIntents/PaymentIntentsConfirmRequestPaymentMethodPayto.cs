using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payto information. This must be provided if <c>type</c> is set to <c>payto</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPayto
{
    [JsonProperty("bsb")]
    public PaymentIntentsConfirmRequestPaymentMethodPaytoBsb? Bsb { get; set; }

    [JsonProperty("pay_id")]
    public PaymentIntentsConfirmRequestPaymentMethodPaytoPayId? PayId { get; set; }
}

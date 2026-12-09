using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsConfirmContinueRequest
{
    /// <summary>PIN data to continue a card-present transaction, required only if type = <c>submit_card_pin_data</c>.</summary>
    [JsonProperty("card_pin_data")]
    public PaymentIntentsConfirmContinueRequestCardPinData? CardPinData { get; set; }

    /// <summary>The verification request of micro-deposit.</summary>
    [JsonProperty("micro_deposit")]
    public PaymentIntentsConfirmContinueRequestMicroDeposit? MicroDeposit { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Type of the continue type.</summary>
    /// <seealso cref="PaymentIntentsConfirmContinueRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CustomsDeclarationsCreateRequest
{
    /// <summary>Customs details.</summary>
    [JsonProperty("customs_details")]
    public CustomsDeclarationsCreateRequestCustomsDetails? CustomsDetails { get; set; }

    /// <summary>Unique identifier of the payment intent on which customs declaration will be created.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Shopper details. Will be used for shopper identity check.</summary>
    [JsonProperty("shopper_details")]
    public CustomsDeclarationsCreateRequestShopperDetails? ShopperDetails { get; set; }

    /// <summary>Suborder info, required when there are split orders.</summary>
    [JsonProperty("sub_order")]
    public CustomsDeclarationsCreateRequestSubOrder? SubOrder { get; set; }
}

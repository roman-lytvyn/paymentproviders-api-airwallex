using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CustomsDeclarationsUpdateRequest
{
    /// <summary>China customs code.</summary>
    [JsonProperty("customs_code")]
    public string? CustomsCode { get; set; }

    /// <summary>Merchant's registered name in customs system. Maximum length is 256.</summary>
    [JsonProperty("merchant_customs_name")]
    public string? MerchantCustomsName { get; set; }

    /// <summary>Merchant's registered number in customs system. Maximum length is 32.</summary>
    [JsonProperty("merchant_customs_number")]
    public string? MerchantCustomsNumber { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Shopper details. Will be used to update shopper identity check information.</summary>
    [JsonProperty("shopper_details")]
    public CustomsDeclarationsUpdateRequestShopperDetails? ShopperDetails { get; set; }

    /// <summary>Suborder amount. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("sub_order_amount")]
    public decimal? SubOrderAmount { get; set; }
}

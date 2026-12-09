using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Customs details.</summary>
public class CustomsDeclarationsCreateRequestCustomsDetails
{
    /// <summary>China customs code, please refer to here for information https://www.airwallex.com/docs/payments/apac/wechat-pay/customs-declaration,https://www.airwallex.com/docs/payments/apac/alipay/customs-declaration.</summary>
    [JsonProperty("customs_code")]
    public string? CustomsCode { get; set; }

    /// <summary>Merchant's registered name in customs system. Maximum length is 256.</summary>
    [JsonProperty("merchant_customs_name")]
    public string? MerchantCustomsName { get; set; }

    /// <summary>Merchant's registered number in customs system. Maximum length is 32.</summary>
    [JsonProperty("merchant_customs_number")]
    public string? MerchantCustomsNumber { get; set; }
}

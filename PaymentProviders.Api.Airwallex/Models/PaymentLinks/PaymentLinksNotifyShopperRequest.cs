using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentLinksNotifyShopperRequest
{
    /// <summary>Shopper email address.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }
}

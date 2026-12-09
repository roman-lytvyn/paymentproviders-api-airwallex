using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Verkkopankki information. This must be provided if <c>type</c> is set to <c>verkkopankki</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodVerkkopankki
{
    /// <summary>The name of the bank. One of <c>aktia</c>, <c>danske</c>, <c>handelsbanken</c>, <c>nordea</c>, <c>osuuspankki</c>, <c>pop_pankki</c>, <c>s_pankki</c>, <c>saastopankki</c>, <c>tapiola</c>, <c>alandsbanken</c>.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

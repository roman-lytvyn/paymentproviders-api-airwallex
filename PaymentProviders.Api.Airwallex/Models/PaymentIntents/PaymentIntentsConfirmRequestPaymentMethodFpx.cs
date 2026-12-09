using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>FPX Transfer information. This must be provided if <c>type</c> is set to <c>fpx</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodFpx
{
    /// <summary>The name of the bank. One of <c>affin</c>, <c>agrobank</c>, <c>alliance</c>, <c>ambank</c>, <c>bank_islam</c>, <c>muamalat</c>, <c>rakyat</c>, <c>bsn</c>, <c>cimb_clicks</c>, <c>hong_leong</c>, <c>hsbc</c>, <c>kfh</c>, <c>maybank2u</c>, <c>ocbc</c>, <c>public_bank</c>, <c>rhb</c>, <c>standard_chartered</c>, <c>uob</c>. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>Phone number of the shopper.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

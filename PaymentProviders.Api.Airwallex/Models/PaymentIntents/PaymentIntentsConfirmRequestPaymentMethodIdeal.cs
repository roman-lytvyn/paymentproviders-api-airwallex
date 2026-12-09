using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>i DEAL information. It takes effect when <c>type</c> is set to <c>ideal</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodIdeal
{
    /// <summary>The name of the bank. One of <c>rabobank</c>, <c>abn_amro</c>, <c>van_lanschot_kempen</c>, <c>triodos</c>, <c>ing</c>, <c>sns</c>, <c>asn</c>, <c>regiobank</c>, <c>knab</c>, <c>bunq</c>, <c>revolut</c>, <c>yoursafe</c>, <c>n26</c>, <c>nationale_nederlanden</c>, <c>buut</c>.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}

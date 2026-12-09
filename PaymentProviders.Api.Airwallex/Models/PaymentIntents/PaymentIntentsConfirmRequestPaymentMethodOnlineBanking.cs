using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Online Banking information. This must be provided if <c>type</c> is set to <c>online_banking</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOnlineBanking
{
    /// <summary>The name of the bank. Supported banks are: TH: <c>bangkok</c>, <c>krungsri</c>, <c>krungthai</c>, <c>siam_commercial</c>, <c>kasikorn</c>. EE: <c>citadele</c>, <c>lhv</c>, <c>seb</c>, <c>luminor</c>, <c>revolut</c>, <c>swedbank</c>, <c>coop</c>, <c>n26</c>. LV: <c>swedbank</c>, <c>seb</c>, <c>luminor</c>, <c>citadele</c>, <c>revolut</c>, <c>n26</c>. LT: <c>swedbank</c>, <c>seb</c>, <c>luminor</c>, <c>revolut</c>, <c>siauliu</c>, <c>citadele</c>, <c>medicinos</c>, <c>lithuanian_credit_union</c>. ID: <c>permatanet</c>, <c>muamalat_id</c>, <c>cimb_clicks</c>, <c>danamon</c>, <c>bca</c>, <c>bri</c>. VN: <c>techcombank</c>, <c>vietinbank</c>, <c>bidv</c>, <c>sacombank</c>, <c>vietcombank</c>, <c>military_bank</c>, <c>agribank</c>, <c>oceanbank</c>, <c>shb</c>, <c>vib</c>, <c>maritime</c>, <c>eximbank</c>, <c>namabank</c>, <c>saigonbank</c>, <c>vietabank</c>, <c>vpbank</c>, <c>tien_phong</c>, <c>seabank</c>, <c>pgbank</c>, <c>gpbank</c>, <c>bacabank</c>, <c>abbank</c>, <c>dongabank</c>, <c>acb</c>, <c>hdbank</c>, <c>navibank</c>, <c>ocb</c>, <c>lvpb</c>, <c>bao_viet</c>. PH: <c>bpi</c>. You can call API to retrieve the available bank names.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. One of: <c>TH</c>, <c>EE</c>, <c>LV</c>, <c>LT</c>, <c>VN</c>, <c>ID</c>, <c>PH</c>, <c>KR</c>.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Email address of the shopper. Required when <c>country_code</c> is <c>EE</c>, <c>LV</c>, <c>LT</c>, <c>VN</c> or <c>ID</c>.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper. Required when <c>country_code</c> is <c>EE</c>, <c>LV</c>, <c>LT</c>, <c>VN</c> or <c>ID</c>.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>Phone number of the shopper. Required when <c>country_code</c> is <c>EE</c>, <c>LV</c>, <c>LT</c>, <c>VN</c> or <c>ID</c>.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}

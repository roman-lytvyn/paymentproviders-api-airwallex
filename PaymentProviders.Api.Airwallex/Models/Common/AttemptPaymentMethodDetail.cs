using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment Method used by the Payment Attempt.</summary>
public class AttemptPaymentMethodDetail
{
    /// <summary>ACH Direct Debit information.</summary>
    [JsonProperty("ach_direct_debit")]
    public AchDirectDebit? AchDirectDebit { get; set; }

    /// <summary>Airwallex Pay information.</summary>
    [JsonProperty("airwallex_pay")]
    public AirwallexPay? AirwallexPay { get; set; }

    /// <summary>Alfamart information.</summary>
    [JsonProperty("alfamart")]
    public Alfamart? Alfamart { get; set; }

    /// <summary>Alipay CN information.</summary>
    [JsonProperty("alipaycn")]
    public Alipaycn? Alipaycn { get; set; }

    /// <summary>Alipay HK information.</summary>
    [JsonProperty("alipayhk")]
    public AlipayConnect? Alipayhk { get; set; }

    /// <summary>Apple pay information.</summary>
    [JsonProperty("applepay")]
    public Applepay? Applepay { get; set; }

    /// <summary>Atome information.</summary>
    [JsonProperty("atome")]
    public Atome? Atome { get; set; }

    /// <summary>BACS Direct Debit information.</summary>
    [JsonProperty("bacs_direct_debit")]
    public BacsDirectDebit? BacsDirectDebit { get; set; }

    /// <summary>Bancontact information.</summary>
    [JsonProperty("bancontact")]
    public Bancontact? Bancontact { get; set; }

    /// <summary>Bank Transfer information.</summary>
    [JsonProperty("bank_transfer")]
    public BankTransfer? BankTransfer { get; set; }

    /// <summary>BECS Direct Debit information.</summary>
    [JsonProperty("becs_direct_debit")]
    public BecsDirectDebit? BecsDirectDebit { get; set; }

    /// <summary>Bit Pay information.</summary>
    [JsonProperty("bitpay")]
    public Bitpay? Bitpay { get; set; }

    /// <summary>BLIK information.</summary>
    [JsonProperty("blik")]
    public Blik? Blik { get; set; }

    /// <summary>Boost information.</summary>
    [JsonProperty("boost")]
    public Boost? Boost { get; set; }

    /// <summary>Card information.</summary>
    [JsonProperty("card")]
    public CardAttempt? Card { get; set; }

    /// <summary>Card-present information.</summary>
    [JsonProperty("card_present")]
    public CardPresent? CardPresent { get; set; }

    /// <summary>Cash App Pay information.</summary>
    [JsonProperty("cash_app_pay")]
    public CashAppPay? CashAppPay { get; set; }

    /// <summary>Time at which the Payment Method was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Customer id.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Dana information.</summary>
    [JsonProperty("dana")]
    public AlipayConnect? Dana { get; set; }

    /// <summary>Doku E-Wallet information.</summary>
    [JsonProperty("doku_ewallet")]
    public DokuEwallet? DokuEwallet { get; set; }

    /// <summary>Dragonpay information.</summary>
    [JsonProperty("dragonpay")]
    public Dragonpay? Dragonpay { get; set; }

    /// <summary>Duit Now information.</summary>
    [JsonProperty("duit_now")]
    public DuitNow? DuitNow { get; set; }

    /// <summary>EFT Direct Debit information.</summary>
    [JsonProperty("eft_direct_debit")]
    public EftDirectDebit? EftDirectDebit { get; set; }

    /// <summary>EPS information.</summary>
    [JsonProperty("eps")]
    public Eps? Eps { get; set; }

    /// <summary>ESUN information.</summary>
    [JsonProperty("esun")]
    public Esun? Esun { get; set; }

    /// <summary>Family Mart information.</summary>
    [JsonProperty("family_mart")]
    public FamilyMart? FamilyMart { get; set; }

    /// <summary>FPS information.</summary>
    [JsonProperty("fps")]
    public Fps? Fps { get; set; }

    /// <summary>FPX information.</summary>
    [JsonProperty("fpx")]
    public Fpx? Fpx { get; set; }

    /// <summary>Gcash information.</summary>
    [JsonProperty("gcash")]
    public AlipayConnect? Gcash { get; set; }

    /// <summary>Go Pay information.</summary>
    [JsonProperty("go_pay")]
    public GoPay? GoPay { get; set; }

    /// <summary>Google pay information.</summary>
    [JsonProperty("googlepay")]
    public Googlepay? Googlepay { get; set; }

    /// <summary>Grab Pay information.</summary>
    [JsonProperty("grabpay")]
    public Grabpay? Grabpay { get; set; }

    /// <summary>Hi-Life information.</summary>
    [JsonProperty("hi_life")]
    public HiLife? HiLife { get; set; }

    /// <summary>Unique identifier for the Payment Method.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>i DEAL information.</summary>
    [JsonProperty("ideal")]
    public Ideal? Ideal { get; set; }

    /// <summary>Indomaret information.</summary>
    [JsonProperty("indomaret")]
    public Indomaret? Indomaret { get; set; }

    /// <summary>Jenius Pay information.</summary>
    [JsonProperty("jenius_pay")]
    public JeniusPay? JeniusPay { get; set; }

    /// <summary>Kakaopay information.</summary>
    [JsonProperty("kakaopay")]
    public AlipayConnect? Kakaopay { get; set; }

    /// <summary>Klarna information.</summary>
    [JsonProperty("klarna")]
    public Klarna? Klarna { get; set; }

    /// <summary>Konbini information.</summary>
    [JsonProperty("konbini")]
    public Konbini? Konbini { get; set; }

    /// <summary>Link Aja information.</summary>
    [JsonProperty("linkaja")]
    public Linkaja? Linkaja { get; set; }

    /// <summary>Maxima information.</summary>
    [JsonProperty("maxima")]
    public Maxima? Maxima { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Payment Method. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Multibanco information.</summary>
    [JsonProperty("multibanco")]
    public Multibanco? Multibanco { get; set; }

    /// <summary>My Bank information.</summary>
    [JsonProperty("mybank")]
    public Mybank? Mybank { get; set; }

    /// <summary>Narvesen information.</summary>
    [JsonProperty("narvesen")]
    public Narvesen? Narvesen { get; set; }

    /// <summary>Online Banking information.</summary>
    [JsonProperty("online_banking")]
    public OnlineBanking? OnlineBanking { get; set; }

    /// <summary>OVO information.</summary>
    [JsonProperty("ovo")]
    public Ovo? Ovo { get; set; }

    /// <summary>P24 information.</summary>
    [JsonProperty("p24")]
    public P24? P24 { get; set; }

    /// <summary>Pay Now information.</summary>
    [JsonProperty("pay_now")]
    public PayNow? PayNow { get; set; }

    /// <summary>Pay by Bank app information.</summary>
    [JsonProperty("paybybankapp")]
    public Paybybankapp? Paybybankapp { get; set; }

    /// <summary>Pay Easy information.</summary>
    [JsonProperty("payeasy")]
    public Payeasy? Payeasy { get; set; }

    /// <summary>Pay Pal information.</summary>
    [JsonProperty("paypal")]
    public Paypal? Paypal { get; set; }

    /// <summary>Paypost information.</summary>
    [JsonProperty("paypost")]
    public Paypost? Paypost { get; set; }

    /// <summary>paysafecard information.</summary>
    [JsonProperty("paysafecard")]
    public Paysafecard? Paysafecard { get; set; }

    /// <summary>Paysafecash information.</summary>
    [JsonProperty("paysafecash")]
    public Paysafecash? Paysafecash { get; set; }

    /// <summary>Paysera information.</summary>
    [JsonProperty("paysera")]
    public Paysera? Paysera { get; set; }

    /// <summary>Payto information.</summary>
    [JsonProperty("payto")]
    public Payto? Payto { get; set; }

    /// <summary>Pay U information.</summary>
    [JsonProperty("payu")]
    public Payu? Payu { get; set; }

    /// <summary>Perlas terminals information.</summary>
    [JsonProperty("perlas_terminals")]
    public PerlasTerminals? PerlasTerminals { get; set; }

    /// <summary>Prompt Pay information.</summary>
    [JsonProperty("prompt_pay")]
    public PromptPay? PromptPay { get; set; }

    /// <summary>Rabbit LINE Pay information.</summary>
    [JsonProperty("rabbit_line_pay")]
    public AlipayConnect? RabbitLinePay { get; set; }

    /// <summary>Satispay information.</summary>
    [JsonProperty("satispay")]
    public Satispay? Satispay { get; set; }

    /// <summary>SEPA Direct Debit information.</summary>
    [JsonProperty("sepa_direct_debit")]
    public SepaDirectDebit? SepaDirectDebit { get; set; }

    /// <summary>7-Eleven information.</summary>
    [JsonProperty("seven_eleven")]
    public SevenEleven? SevenEleven { get; set; }

    /// <summary>Boost information.</summary>
    [JsonProperty("shopee_pay")]
    public ShopeePay? ShopeePay { get; set; }

    /// <summary>Skrill information.</summary>
    [JsonProperty("skrill")]
    public Skrill? Skrill { get; set; }

    /// <summary>Status of the Payment Method. One of <c>CREATED</c>, <c>DISABLED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Tabby information.</summary>
    [JsonProperty("tabby")]
    public Tabby? Tabby { get; set; }

    /// <summary>TNG information.</summary>
    [JsonProperty("tng")]
    public AlipayConnect? Tng { get; set; }

    /// <summary>Truemoney information.</summary>
    [JsonProperty("truemoney")]
    public AlipayConnect? Truemoney { get; set; }

    /// <summary>Trustly information.</summary>
    [JsonProperty("trustly")]
    public Trustly? Trustly { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>card_present</c>, <c>applepay</c>, <c>wechatpay</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>googlepay</c>, <c>gcash</c>, <c>dana</c>, <c>kakaopay</c>, <c>tng</c>, <c>truemoney</c>, <c>rabbit_line_pay</c>, <c>family_mart</c>, <c>hi_life</c>, <c>esun</c>, <c>boost</c>, <c>shopee_pay</c>, <c>fpx</c>, <c>bank_transfer</c>, <c>alfamart</c>, <c>doku_ewallet</c>, <c>grabpay</c>, <c>indomaret</c>, <c>konbini</c>, <c>online_banking</c>, <c>payeasy</c>, <c>seven_eleven</c>, <c>skrill</c>, <c>eps</c>, <c>bancontact</c>, <c>ideal</c>, <c>multibanco</c>, <c>p24</c>, <c>trustly</c>, <c>dragonpay</c>, <c>blik</c>, <c>mybank</c>, <c>paybybankapp</c>, <c>verkkopankki</c>, <c>maxima</c>, <c>narvesen</c>, <c>paypost</c>, <c>perlas_terminals</c>, <c>paysafecash</c>, <c>paysafecard</c>, <c>paysera</c>, <c>satispay</c>, <c>atome</c>, <c>duit_now</c>, <c>pay_now</c>, <c>prompt_pay</c>, <c>go_pay</c>, <c>jenius_pay</c>, <c>fps</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>klarna</c>, <c>sepa_direct_debit</c>, <c>korean_local_card</c>, <c>payco</c>, <c>samsung_pay</c>, <c>naver_pay</c>, <c>toss_pay</c>, <c>ovo</c>, <c>bitpay</c>, <c>linkaja</c>, <c>eft_direct_debit</c>, <c>zip</c>, <c>afterpay</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Last time at which the Payment Method was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Verkkopankki information.</summary>
    [JsonProperty("verkkopankki")]
    public Verkkopankki? Verkkopankki { get; set; }

    /// <summary>WeChat Pay information.</summary>
    [JsonProperty("wechatpay")]
    public WechatPay? Wechatpay { get; set; }

    /// <summary>Zip information.</summary>
    [JsonProperty("zip")]
    public Zip? Zip { get; set; }
}

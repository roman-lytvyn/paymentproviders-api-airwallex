using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method to use for the Payment Intent.</summary>
public class PaymentIntentsConfirmRequestPaymentMethod
{
    /// <summary>ACH Direct Debit information.</summary>
    [JsonProperty("ach_direct_debit")]
    public PaymentIntentsConfirmRequestPaymentMethodAchDirectDebit? AchDirectDebit { get; set; }

    /// <summary>Afterpay information. This must be provided if <c>type</c> is set to <c>afterpay</c>.</summary>
    [JsonProperty("afterpay")]
    public PaymentIntentsConfirmRequestPaymentMethodAfterpay? Afterpay { get; set; }

    /// <summary>Alframart information. This must be provided if <c>type</c> is set to <c>alfamart</c>.</summary>
    [JsonProperty("alfamart")]
    public PaymentIntentsConfirmRequestPaymentMethodAlfamart? Alfamart { get; set; }

    /// <summary>Alipay CN information. This must be provided if <c>type</c> is set to <c>alipaycn</c>.</summary>
    [JsonProperty("alipaycn")]
    public PaymentIntentsConfirmRequestPaymentMethodAlipaycn? Alipaycn { get; set; }

    /// <summary>Alipay HK information. This must be provided if <c>type</c> is set to <c>alipayhk</c>.</summary>
    [JsonProperty("alipayhk")]
    public PaymentIntentsConfirmRequestPaymentMethodAlipayhk? Alipayhk { get; set; }

    /// <summary>Applepay information. This must be provided if <c>type</c> is set to <c>applepay</c>.</summary>
    [JsonProperty("applepay")]
    public PaymentIntentsConfirmRequestPaymentMethodApplepay? Applepay { get; set; }

    /// <summary>Atome information. This must be provided if <c>type</c> is set to <c>atome</c>.</summary>
    [JsonProperty("atome")]
    public PaymentIntentsConfirmRequestPaymentMethodAtome? Atome { get; set; }

    /// <summary>BACS Direct Debit information.</summary>
    [JsonProperty("bacs_direct_debit")]
    public PaymentIntentsConfirmRequestPaymentMethodBacsDirectDebit? BacsDirectDebit { get; set; }

    /// <summary>Bancontact information. This must be provided if <c>type</c> is set to <c>bancontact</c>.</summary>
    [JsonProperty("bancontact")]
    public PaymentIntentsConfirmRequestPaymentMethodBancontact? Bancontact { get; set; }

    /// <summary>Bank Transfer information. This must be provided if <c>type</c> is set to <c>bank_transfer</c>.</summary>
    [JsonProperty("bank_transfer")]
    public PaymentIntentsConfirmRequestPaymentMethodBankTransfer? BankTransfer { get; set; }

    /// <summary>BECS Direct Debit information. This must be provided if <c>type</c> is set to <c>becs_direct_debit</c>.</summary>
    [JsonProperty("becs_direct_debit")]
    public PaymentIntentsConfirmRequestPaymentMethodBecsDirectDebit? BecsDirectDebit { get; set; }

    /// <summary>Bit Pay information. This must be provided if <c>type</c> is set to <c>bitpay</c>.</summary>
    [JsonProperty("bitpay")]
    public PaymentIntentsConfirmRequestPaymentMethodBitpay? Bitpay { get; set; }

    /// <summary>BLIK information. This must be provided if <c>type</c> is set to <c>blik</c>.</summary>
    [JsonProperty("blik")]
    public PaymentIntentsConfirmRequestPaymentMethodBlik? Blik { get; set; }

    /// <summary>Boost information. It takes effect when <c>type</c> is set to <c>boost</c>.</summary>
    [JsonProperty("boost")]
    public PaymentIntentsConfirmRequestPaymentMethodBoost? Boost { get; set; }

    /// <summary>Card information. This must be provided if <c>type</c> is set to <c>card</c>.</summary>
    [JsonProperty("card")]
    public PaymentIntentsConfirmRequestPaymentMethodCard? Card { get; set; }

    /// <summary>Information required for card-present transactions. This must be provided if <c>type</c> is set to <c>card_present</c>.</summary>
    [JsonProperty("card_present")]
    public PaymentIntentsConfirmRequestPaymentMethodCardPresent? CardPresent { get; set; }

    /// <summary>cash app pay information. This must be provided if <c>type</c> is set to <c>cash_app_pay</c>.</summary>
    [JsonProperty("cash_app_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodCashAppPay? CashAppPay { get; set; }

    /// <summary>Dana information. This must be provided if <c>type</c> is set to <c>dana</c>.</summary>
    [JsonProperty("dana")]
    public PaymentIntentsConfirmRequestPaymentMethodDana? Dana { get; set; }

    /// <summary>Doku E-Wallet information. This must be provided if <c>type</c> is set to <c>doku_ewallet</c>.</summary>
    [JsonProperty("doku_ewallet")]
    public PaymentIntentsConfirmRequestPaymentMethodDokuEwallet? DokuEwallet { get; set; }

    /// <summary>Dragonpay information. It takes effect when <c>type</c> is set to <c>dragonpay</c>.</summary>
    [JsonProperty("dragonpay")]
    public PaymentIntentsConfirmRequestPaymentMethodDragonpay? Dragonpay { get; set; }

    /// <summary>Duit Now information. It takes effect when <c>type</c> is set to <c>duit_now</c>.</summary>
    [JsonProperty("duit_now")]
    public PaymentIntentsConfirmRequestPaymentMethodDuitNow? DuitNow { get; set; }

    /// <summary>EFT Direct Debit information.</summary>
    [JsonProperty("eft_direct_debit")]
    public PaymentIntentsConfirmRequestPaymentMethodEftDirectDebit? EftDirectDebit { get; set; }

    /// <summary>EPS information. It takes effect when <c>type</c> is set to <c>eps</c>.</summary>
    [JsonProperty("eps")]
    public PaymentIntentsConfirmRequestPaymentMethodEps? Eps { get; set; }

    /// <summary>ESUN information. It takes effect when <c>type</c> is set to <c>esun</c>.</summary>
    [JsonProperty("esun")]
    public PaymentIntentsConfirmRequestPaymentMethodEsun? Esun { get; set; }

    /// <summary>Family Mart information. It takes effect when <c>type</c> is set to <c>family_mart</c>.</summary>
    [JsonProperty("family_mart")]
    public PaymentIntentsConfirmRequestPaymentMethodFamilyMart? FamilyMart { get; set; }

    /// <summary>FPS information. This must be provided if <c>type</c> is set to <c>fps</c>.</summary>
    [JsonProperty("fps")]
    public PaymentIntentsConfirmRequestPaymentMethodFps? Fps { get; set; }

    /// <summary>FPX Transfer information. This must be provided if <c>type</c> is set to <c>fpx</c>.</summary>
    [JsonProperty("fpx")]
    public PaymentIntentsConfirmRequestPaymentMethodFpx? Fpx { get; set; }

    /// <summary>Gcash information. This must be provided if <c>type</c> is set to <c>gcash</c>.</summary>
    [JsonProperty("gcash")]
    public PaymentIntentsConfirmRequestPaymentMethodGcash? Gcash { get; set; }

    /// <summary>Go Pay information. It takes effect when <c>type</c> is set to <c>go_pay</c>.</summary>
    [JsonProperty("go_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodGoPay? GoPay { get; set; }

    /// <summary>Googlepay information. This must be provided if <c>type</c> is set to <c>googlepay</c>.</summary>
    [JsonProperty("googlepay")]
    public PaymentIntentsConfirmRequestPaymentMethodGooglepay? Googlepay { get; set; }

    /// <summary>Grab Pay information. It takes effect when <c>type</c> is set to <c>grabpay</c>.</summary>
    [JsonProperty("grabpay")]
    public PaymentIntentsConfirmRequestPaymentMethodGrabpay? Grabpay { get; set; }

    /// <summary>Hi-Life information. It takes effect when <c>type</c> is set to <c>hi_life</c>.</summary>
    [JsonProperty("hi_life")]
    public PaymentIntentsConfirmRequestPaymentMethodHiLife? HiLife { get; set; }

    /// <summary>The unique identifier of the payment method. If this field is provided, you must also include either <c>payment_consent</c> or <c>triggered_by</c>. Requests that include <c>payment_method.id</c> without either of these fields are rejected with a <c>validation_error</c>.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>i DEAL information. It takes effect when <c>type</c> is set to <c>ideal</c>.</summary>
    [JsonProperty("ideal")]
    public PaymentIntentsConfirmRequestPaymentMethodIdeal? Ideal { get; set; }

    /// <summary>Indomaret information. This must be provided if <c>type</c> is set to <c>indomaret</c>.</summary>
    [JsonProperty("indomaret")]
    public PaymentIntentsConfirmRequestPaymentMethodIndomaret? Indomaret { get; set; }

    /// <summary>Jenius Pay information. This must be provided if <c>type</c> is set to <c>jenius_pay</c>.</summary>
    [JsonProperty("jenius_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodJeniusPay? JeniusPay { get; set; }

    /// <summary>Kakaopay information. This must be provided if <c>type</c> is set to <c>kakaopay</c>.</summary>
    [JsonProperty("kakaopay")]
    public PaymentIntentsConfirmRequestPaymentMethodKakaopay? Kakaopay { get; set; }

    /// <summary>Klarna information. This must be provided if <c>type</c> is set to <c>klarna</c>.</summary>
    [JsonProperty("klarna")]
    public PaymentIntentsConfirmRequestPaymentMethodKlarna? Klarna { get; set; }

    /// <summary>Konbini information. This must be provided if <c>type</c> is set to <c>konbini</c>.</summary>
    [JsonProperty("konbini")]
    public PaymentIntentsConfirmRequestPaymentMethodKonbini? Konbini { get; set; }

    /// <summary>Link Aja information. This must be provided if <c>type</c> is set to <c>linkaja</c>.</summary>
    [JsonProperty("linkaja")]
    public PaymentIntentsConfirmRequestPaymentMethodLinkaja? Linkaja { get; set; }

    /// <summary>Maxima information. This must be provided if <c>type</c> is set to <c>maxima</c>.</summary>
    [JsonProperty("maxima")]
    public PaymentIntentsConfirmRequestPaymentMethodMaxima? Maxima { get; set; }

    /// <summary>Multibanco information. This must be provided if <c>type</c> is set to <c>multibanco</c>.</summary>
    [JsonProperty("multibanco")]
    public PaymentIntentsConfirmRequestPaymentMethodMultibanco? Multibanco { get; set; }

    /// <summary>My Bank information. This must be provided if <c>type</c> is set to <c>mybank</c>.</summary>
    [JsonProperty("mybank")]
    public PaymentIntentsConfirmRequestPaymentMethodMybank? Mybank { get; set; }

    /// <summary>Narvesen information. This must be provided if <c>type</c> is set to <c>narvesen</c>.</summary>
    [JsonProperty("narvesen")]
    public PaymentIntentsConfirmRequestPaymentMethodNarvesen? Narvesen { get; set; }

    /// <summary>Octopus method information. It takes effect when <c>type</c> is set to <c>octopus</c>.</summary>
    [JsonProperty("octopus")]
    public PaymentIntentsConfirmRequestPaymentMethodOctopus? Octopus { get; set; }

    /// <summary>Online Banking information. This must be provided if <c>type</c> is set to <c>online_banking</c>.</summary>
    [JsonProperty("online_banking")]
    public PaymentIntentsConfirmRequestPaymentMethodOnlineBanking? OnlineBanking { get; set; }

    /// <summary>OVO information. It takes effect when <c>type</c> is set to <c>ovo</c>.</summary>
    [JsonProperty("ovo")]
    public PaymentIntentsConfirmRequestPaymentMethodOvo? Ovo { get; set; }

    /// <summary>P24 information. This must be provided if <c>type</c> is set to <c>p24</c>.</summary>
    [JsonProperty("p24")]
    public PaymentIntentsConfirmRequestPaymentMethodP24? P24 { get; set; }

    /// <summary>Pay Now information. It takes effect when <c>type</c> is set to <c>pay_now</c>.</summary>
    [JsonProperty("pay_now")]
    public PaymentIntentsConfirmRequestPaymentMethodPayNow? PayNow { get; set; }

    /// <summary>Pay by Bank app information. This must be provided if <c>type</c> is set to <c>paybybankapp</c>.</summary>
    [JsonProperty("paybybankapp")]
    public PaymentIntentsConfirmRequestPaymentMethodPaybybankapp? Paybybankapp { get; set; }

    /// <summary>Pay Easy information. This must be provided if <c>type</c> is set to <c>payeasy</c>.</summary>
    [JsonProperty("payeasy")]
    public PaymentIntentsConfirmRequestPaymentMethodPayeasy? Payeasy { get; set; }

    /// <summary>Pay Pal information. It takes effect when <c>type</c> is set to <c>paypal</c>.</summary>
    [JsonProperty("paypal")]
    public PaymentIntentsConfirmRequestPaymentMethodPaypal? Paypal { get; set; }

    /// <summary>Pay Post information. This must be provided if <c>type</c> is set to <c>paypost</c>.</summary>
    [JsonProperty("paypost")]
    public PaymentIntentsConfirmRequestPaymentMethodPaypost? Paypost { get; set; }

    /// <summary>paysafecard information. This must be provided if <c>type</c> is set to <c>paysafecard</c>.</summary>
    [JsonProperty("paysafecard")]
    public PaymentIntentsConfirmRequestPaymentMethodPaysafecard? Paysafecard { get; set; }

    /// <summary>Paysafecash information. This must be provided if <c>type</c> is set to <c>paysafecash</c>.</summary>
    [JsonProperty("paysafecash")]
    public PaymentIntentsConfirmRequestPaymentMethodPaysafecash? Paysafecash { get; set; }

    /// <summary>Paysera information. This must be provided if <c>type</c> is set to <c>paysera</c>.</summary>
    [JsonProperty("paysera")]
    public PaymentIntentsConfirmRequestPaymentMethodPaysera? Paysera { get; set; }

    /// <summary>Payto information. This must be provided if <c>type</c> is set to <c>payto</c>.</summary>
    [JsonProperty("payto")]
    public PaymentIntentsConfirmRequestPaymentMethodPayto? Payto { get; set; }

    /// <summary>Pay U information. This must be provided if <c>type</c> is set to <c>payu</c>.</summary>
    [JsonProperty("payu")]
    public PaymentIntentsConfirmRequestPaymentMethodPayu? Payu { get; set; }

    /// <summary>Perlas terminals information. This must be provided if <c>type</c> is set to <c>perlas_terminals</c>.</summary>
    [JsonProperty("perlas_terminals")]
    public PaymentIntentsConfirmRequestPaymentMethodPerlasTerminals? PerlasTerminals { get; set; }

    /// <summary>Prompt Pay information. It takes effect when <c>type</c> is set to <c>prompt_pay</c>.</summary>
    [JsonProperty("prompt_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodPromptPay? PromptPay { get; set; }

    /// <summary>Rabbit LINE Pay information. This must be provided if <c>type</c> is set to <c>rabbit_line_pay</c>.</summary>
    [JsonProperty("rabbit_line_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodRabbitLinePay? RabbitLinePay { get; set; }

    /// <summary>Satispay information. This must be provided if <c>type</c> is set to <c>satispay</c>.</summary>
    [JsonProperty("satispay")]
    public PaymentIntentsConfirmRequestPaymentMethodSatispay? Satispay { get; set; }

    /// <summary>SEPA Direct Debit information.</summary>
    [JsonProperty("sepa_direct_debit")]
    public PaymentIntentsConfirmRequestPaymentMethodSepaDirectDebit? SepaDirectDebit { get; set; }

    /// <summary>7-Eleven information. It takes effect when if <c>type</c> is set to <c>seven_eleven</c>.</summary>
    [JsonProperty("seven_eleven")]
    public PaymentIntentsConfirmRequestPaymentMethodSevenEleven? SevenEleven { get; set; }

    /// <summary>Shopee Pay information. It takes effect when <c>type</c> is set to <c>shopee_pay</c>.</summary>
    [JsonProperty("shopee_pay")]
    public PaymentIntentsConfirmRequestPaymentMethodShopeePay? ShopeePay { get; set; }

    /// <summary>Skrill information. This must be provided if <c>type</c> is set to <c>skrill</c>.</summary>
    [JsonProperty("skrill")]
    public PaymentIntentsConfirmRequestPaymentMethodSkrill? Skrill { get; set; }

    /// <summary>Tabby method information. This must be provided if <c>type</c> is set to <c>tabby</c>.</summary>
    [JsonProperty("tabby")]
    public PaymentIntentsConfirmRequestPaymentMethodTabby? Tabby { get; set; }

    /// <summary>Tng information. This must be provided if <c>type</c> is set to <c>tng</c>.</summary>
    [JsonProperty("tng")]
    public PaymentIntentsConfirmRequestPaymentMethodTng? Tng { get; set; }

    /// <summary>Truemoney information. This must be provided if <c>type</c> is set to <c>truemoney</c>.</summary>
    [JsonProperty("truemoney")]
    public PaymentIntentsConfirmRequestPaymentMethodTruemoney? Truemoney { get; set; }

    /// <summary>Trustly information. This must be provided if <c>type</c> is set to <c>trustly</c>.</summary>
    [JsonProperty("trustly")]
    public PaymentIntentsConfirmRequestPaymentMethodTrustly? Trustly { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>applepay</c>, <c>wechatpay</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>googlepay</c>, <c>gcash</c>, <c>dana</c>, <c>kakaopay</c>, <c>tng</c>, <c>truemoney</c>, <c>rabbit_line_pay</c>, <c>family_mart</c>, <c>hi_life</c>, <c>esun</c>, <c>boost</c>, <c>shopee_pay</c>, <c>fpx</c>, <c>bank_transfer</c>, <c>alfamart</c>, <c>doku_ewallet</c>, <c>grabpay</c>, <c>indomaret</c>, <c>konbini</c>, <c>online_banking</c>, <c>payeasy</c>, <c>seven_eleven</c>, <c>skrill</c>, <c>eps</c>, <c>bancontact</c>, <c>ideal</c>, <c>multibanco</c>, <c>p24</c>, <c>trustly</c>, <c>dragonpay</c>, <c>blik</c>, <c>mybank</c>, <c>paybybankapp</c>, <c>verkkopankki</c>, <c>maxima</c>, <c>narvesen</c>, <c>paypost</c>, <c>perlas_terminals</c>, <c>paysafecash</c>, <c>paysafecard</c>, <c>paysera</c>, <c>satispay</c>, <c>atome</c>, <c>duit_now</c>, <c>pay_now</c>, <c>prompt_pay</c>, <c>go_pay</c>, <c>linkaja</c>, <c>jenius_pay</c>, <c>fps</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>klarna</c>, <c>sepa_direct_debit</c>, <c>korean_local_card</c>, <c>payco</c>, <c>samsung_pay</c>, <c>naver_pay</c>, <c>toss_pay</c>, <c>ovo</c>, <c>bitpay</c>, <c>eft_direct_debit</c>, <c>zip</c>, <c>afterpay</c>, <c>tabby</c>, <c>wero</c>, <c>spaylater</c>, <c>jkopay</c>, <c>affirm</c>, <c>octopus</c>, <c>bizum</c>, <c>swish</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Verkkopankki information. This must be provided if <c>type</c> is set to <c>verkkopankki</c>.</summary>
    [JsonProperty("verkkopankki")]
    public PaymentIntentsConfirmRequestPaymentMethodVerkkopankki? Verkkopankki { get; set; }

    /// <summary>WeChat Pay information. This must be provided if <c>type</c> is set to <c>wechatpay</c>.</summary>
    [JsonProperty("wechatpay")]
    public PaymentIntentsConfirmRequestPaymentMethodWechatpay? Wechatpay { get; set; }

    /// <summary>Zip information. This must be provided if <c>type</c> is set to <c>zip</c>.</summary>
    [JsonProperty("zip")]
    public PaymentIntentsConfirmRequestPaymentMethodZip? Zip { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment Method information that will be used for subsequent payments. When <c>payment_method.type</c> is set to <c>card</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>, <c>googlepay</c>, <c>applepay</c>, caller must provide either the <c>payment_method.id</c> of an existing Payment Method or the full payload of payment method information with which we will generate a new Payment Method.</summary>
public class PaymentConsentsVerifyRequestPaymentMethod
{
    /// <summary>ACH Direct Debit information.</summary>
    [JsonProperty("ach_direct_debit")]
    public PaymentConsentsVerifyRequestPaymentMethodAchDirectDebit? AchDirectDebit { get; set; }

    /// <summary>Alipaycn information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("alipaycn")]
    public PaymentConsentsVerifyRequestPaymentMethodAlipaycn? Alipaycn { get; set; }

    /// <summary>Alipayhk information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("alipayhk")]
    public PaymentConsentsVerifyRequestPaymentMethodAlipayhk? Alipayhk { get; set; }

    /// <summary>Apple pay information.</summary>
    [JsonProperty("applepay")]
    public PaymentConsentsVerifyRequestPaymentMethodApplepay? Applepay { get; set; }

    /// <summary>BACS Direct Debit information.</summary>
    [JsonProperty("bacs_direct_debit")]
    public PaymentConsentsVerifyRequestPaymentMethodBacsDirectDebit? BacsDirectDebit { get; set; }

    /// <summary>BECS Direct Debit information.</summary>
    [JsonProperty("becs_direct_debit")]
    public PaymentConsentsVerifyRequestPaymentMethodBecsDirectDebit? BecsDirectDebit { get; set; }

    /// <summary>Card information.</summary>
    [JsonProperty("card")]
    public PaymentConsentsVerifyRequestPaymentMethodCard? Card { get; set; }

    /// <summary>Dana information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>.</summary>
    [JsonProperty("dana")]
    public PaymentConsentsVerifyRequestPaymentMethodDana? Dana { get; set; }

    /// <summary>EFT Direct Debit information.</summary>
    [JsonProperty("eft_direct_debit")]
    public PaymentConsentsVerifyRequestPaymentMethodEftDirectDebit? EftDirectDebit { get; set; }

    /// <summary>Gcash information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("gcash")]
    public PaymentConsentsVerifyRequestPaymentMethodGcash? Gcash { get; set; }

    /// <summary>Google pay information.</summary>
    [JsonProperty("googlepay")]
    public PaymentConsentsVerifyRequestPaymentMethodGooglepay? Googlepay { get; set; }

    /// <summary>Unique identifier of the Payment Method attached for subsequent payments.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Kakaopay information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("kakaopay")]
    public PaymentConsentsVerifyRequestPaymentMethodKakaopay? Kakaopay { get; set; }

    /// <summary>Payto information.</summary>
    [JsonProperty("payto")]
    public PaymentConsentsVerifyRequestPaymentMethodPayto? Payto { get; set; }

    /// <summary>Rabbit LINE Pay information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("rabbit_line_pay")]
    public PaymentConsentsVerifyRequestPaymentMethodRabbitLinePay? RabbitLinePay { get; set; }

    /// <summary>SEPA Direct Debit information.</summary>
    [JsonProperty("sepa_direct_debit")]
    public PaymentConsentsVerifyRequestPaymentMethodSepaDirectDebit? SepaDirectDebit { get; set; }

    /// <summary>Tng information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("tng")]
    public PaymentConsentsVerifyRequestPaymentMethodTng? Tng { get; set; }

    /// <summary>Truemoney information. <c>flow</c> can be one of <c>qrcode</c>, <c>mobile_web</c>, <c>mobile_app</c>.</summary>
    [JsonProperty("truemoney")]
    public PaymentConsentsVerifyRequestPaymentMethodTruemoney? Truemoney { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>googlepay</c>, <c>applepay</c>, <c>alipayhk</c>, <c>truemoney</c>, <c>gcash</c>, <c>dana</c>, <c>kakaopay</c>, <c>tng</c>, <c>alipaycn</c>, <c>rabbit_line_pay</c>, <c>wechatpay</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Wechat information.</summary>
    [JsonProperty("wechatpay")]
    public PaymentConsentsVerifyRequestPaymentMethodWechatpay? Wechatpay { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment Method information attached for subsequent payments.</summary>
public class PaymentMethodDetailsForConsent
{
    /// <summary>ACH Direct Debit information. Only provided when <c>type</c> is <c>ach_direct_debit</c>.</summary>
    [JsonProperty("ach_direct_debit")]
    public AchDirectDebit? AchDirectDebit { get; set; }

    /// <summary>Alipay CN information. Only provided when <c>type</c> is <c>alipaycn</c>.</summary>
    [JsonProperty("alipaycn")]
    public Alipaycn? Alipaycn { get; set; }

    /// <summary>Alipay HK information. Only provided when <c>type</c> is <c>alipayhk</c>.</summary>
    [JsonProperty("alipayhk")]
    public AlipayConnect? Alipayhk { get; set; }

    /// <summary>Apple pay information. Only provided when <c>type</c> is <c>applepay</c>.</summary>
    [JsonProperty("applepay")]
    public Applepay? Applepay { get; set; }

    /// <summary>BACS Direct Debit information. Only provided when <c>type</c> is <c>bacs_direct_debit</c>.</summary>
    [JsonProperty("bacs_direct_debit")]
    public BacsDirectDebit? BacsDirectDebit { get; set; }

    /// <summary>BECS Direct Debit information. Only provided when <c>type</c> is <c>becs_direct_debit</c>.</summary>
    [JsonProperty("becs_direct_debit")]
    public BecsDirectDebit? BecsDirectDebit { get; set; }

    /// <summary>Card information. Only provided when <c>type</c> is card.</summary>
    [JsonProperty("card")]
    public PaymentAcceptanceCard? Card { get; set; }

    /// <summary>DANA information. Only provided when <c>type</c> is <c>dana</c>.</summary>
    [JsonProperty("dana")]
    public AlipayConnect? Dana { get; set; }

    /// <summary>EFT Direct Debit information. Only provided when <c>type</c> is <c>eft_direct_debit</c>.</summary>
    [JsonProperty("eft_direct_debit")]
    public EftDirectDebit? EftDirectDebit { get; set; }

    /// <summary>GCASH information. Only provided when <c>type</c> is <c>gcash</c>.</summary>
    [JsonProperty("gcash")]
    public AlipayConnect? Gcash { get; set; }

    /// <summary>Google pay information. Only provided when <c>type</c> is <c>googlepay</c>.</summary>
    [JsonProperty("googlepay")]
    public Googlepay? Googlepay { get; set; }

    /// <summary>Unique identifier of the Payment Method attached for subsequent payments. Only provided when <c>type</c> is card.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>KAKAOPAY information. Only provided when <c>type</c> is <c>kakaopay</c>.</summary>
    [JsonProperty("kakaopay")]
    public AlipayConnect? Kakaopay { get; set; }

    /// <summary>Payto information. Only provided when <c>type</c> is <c>payto</c>.</summary>
    [JsonProperty("payto")]
    public Payto? Payto { get; set; }

    /// <summary>SEPA Direct Debit information. Only provided when <c>type</c> is <c>sepa_direct_debit</c>.</summary>
    [JsonProperty("sepa_direct_debit")]
    public SepaDirectDebit? SepaDirectDebit { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>googlepay</c>, <c>applepay</c>, <c>alipayhk</c>, <c>truemoney</c>, <c>gcash</c>, <c>dana</c>, <c>kakaopay</c>, <c>tng</c>, <c>alipaycn</c>, <c>rabbit_line_pay</c>, <c>wechatpay</c>, <c>ach_direct_debit</c>, <c>bacs_direct_debit</c>, <c>becs_direct_debit</c>, <c>sepa_direct_debit</c>, <c>eft_direct_debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment settings of this Billing Checkout.</summary>
public class BillingCheckoutsCreateRequestPaymentOptions
{
    /// <summary>Enables the option to "Request an invoice" for payment. After the customer confirms to pay with this option, the status of Billing Checkout will transit to COMPLETED, and an invoice will be generated. The invoice will inherit the payment_options of this Billing Checkout, and other configurations in invoice_data. Only applicable when mode is <c>PAYMENT</c>, and the type of the customer is <c>BUSINESS</c>.</summary>
    [JsonProperty("pay_by_invoice_enabled")]
    public bool? PayByInvoiceEnabled { get; set; }

    /// <summary>Settings for saving this payment method for future use.</summary>
    [JsonProperty("payment_method_save")]
    public BillingCheckoutsCreateRequestPaymentOptionsPaymentMethodSave? PaymentMethodSave { get; set; }

    /// <summary>Specify which payment methods to display on the hosted checkout page and set their display order. Only methods supported for the specified currency and the customer's country code will appear on the hosted checkout page. Possible enum values when mode is <c>SUBSCRIPTION</c>: <c>card</c>, <c>applepay</c>, <c>googlepay</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>dana</c>, <c>gcash</c>, <c>kakaopay</c>, <c>klarna</c>, <c>rabbit_line_pay</c>, <c>tng</c>, <c>truemoney</c>. Possible enum values when mode is <c>PAYMENT</c>: <c>afterpay</c>, <c>airwallex_pay</c>, <c>alfamart</c>, <c>alipaycn</c>, <c>alipayhk</c>, <c>applepay</c>, <c>atome</c>, <c>au_pay</c>, <c>axs_kiosk</c>, <c>bancontact</c>, <c>bigc</c>,<c>bitpay</c>, <c>bkash</c>, <c>blik</c>, <c>boost</c>, <c>card</c>, <c>cash_app_pay</c>, <c>dana</c>, <c>doku_ewallet</c>, <c>dragonpay</c>, <c>duit_now</c>, <c>d_barai</c>, <c>enets</c>, <c>eps</c>, <c>esun</c>, <c>family_mart</c>, <c>fps</c>, <c>fpx</c>, <c>gcash</c>, <c>giropay</c>, <c>googlepay</c>, <c>go_pay</c>, <c>grabpay</c>, <c>hi_life</c>, <c>ideal</c>, <c>indomaret</c>, <c>jenius_pay</c>, <c>kakaopay</c>, <c>klarna</c>, <c>konbini</c>, <c>korean_local_card</c>, <c>laybuy</c>, <c>line_pay</c>, <c>linkaja</c>, <c>maxima</c>, <c>merpay</c>, <c>multibanco</c>, <c>mybank</c>, <c>narvesen</c>, <c>naver_pay</c>, <c>online_banking</c>, <c>ovo</c>, <c>p24</c>, <c>paybybankapp</c>, <c>payco</c>, <c>payeasy</c>, <c>payeasy_atm</c>, <c>payme</c>, <c>paypal</c>, <c>paypay</c>, <c>paypost</c>, <c>paysafecard</c>, <c>paysafecash</c>, <c>paysera</c>, <c>payu</c>, <c>pay_now</c>, <c>perlas_terminals</c>, <c>permatanet</c>, <c>permata_atm</c>, <c>pix</c>, <c>poli</c>, <c>prompt_pay</c>, <c>rabbit_line_pay</c>, <c>rakuten_pay</c>, <c>safetypay</c>, <c>samsung_pay</c>, <c>sam_kiosk</c>, <c>satispay</c>, <c>seven_eleven</c>, <c>shopee_pay</c>, <c>skrill</c>, <c>sofort</c>, <c>spei</c>, <c>tesco_lotus</c>, <c>tng</c>, <c>toss_pay</c>, <c>truemoney</c>, <c>trustly</c>, <c>twint</c>, <c>upi</c>, <c>venmo</c>, <c>verkkopankki</c>, <c>wechatpay</c>, <c>zip</c>. Possible enum values when mode is <c>SETUP</c>: <c>card</c>.</summary>
    [JsonProperty("payment_method_types")]
    public List<string>? PaymentMethodTypes { get; set; }
}

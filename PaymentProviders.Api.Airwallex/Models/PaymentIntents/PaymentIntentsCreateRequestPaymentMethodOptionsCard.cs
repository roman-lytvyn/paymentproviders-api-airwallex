using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method options for card.</summary>
public class PaymentIntentsCreateRequestPaymentMethodOptionsCard
{
    /// <summary>The authorization type of the card payment. One of <c>final_auth</c>, <c>pre_auth</c>. Only applicable when <c>payment_method</c> is provided. Default to <c>final_auth</c>. Currently only available when <c>brand</c> is <c>visa</c> or <c>mastercard</c>.</summary>
    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    /// <summary>Specifies whether the funds should be requested automatically after the payment is authorized. Only applicable when <c>payment_method</c> is provided. Default to <c>true</c>.</summary>
    [JsonProperty("auto_capture")]
    public bool? AutoCapture { get; set; }

    /// <summary>The channel through which the cardholder inputs the card. One of <c>ecommerce</c>, <c>moto</c>.</summary>
    [JsonProperty("card_input_via")]
    public string? CardInputVia { get; set; }

    /// <summary>Types of transactions where the merchant is allowed to initiate payments because it is a customary, legitimate need of the merchant’s industry. Only applicable for merchant-initiated transactions.</summary>
    /// <seealso cref="PaymentIntentsCreateRequestPaymentMethodOptionsCardMerchantTriggerReason"/>
    [JsonProperty("merchant_trigger_reason")]
    public string? MerchantTriggerReason { get; set; }

    /// <summary>Set it to <c>FORCE_3DS</c> if you want to enforce 3DS with our 3DS provider. Set it to EXTERNAL_3DS if you want to use your own 3DS provider, in this case <c>payment_method_options.card.external_three_ds</c> should be provided in the confirm request. Set it to SKIP_3DS if you want to skip 3DS regardless of the risk score. <c>null</c> by default.</summary>
    [JsonProperty("three_ds_action")]
    public string? ThreeDsAction { get; set; }
}

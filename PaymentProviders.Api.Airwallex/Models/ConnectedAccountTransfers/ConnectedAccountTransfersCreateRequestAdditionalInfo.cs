using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information about the transaction.</summary>
public class ConnectedAccountTransfersCreateRequestAdditionalInfo
{
    /// <summary>Additional information about the card payment funding the connected account transfer.</summary>
    [JsonProperty("card_payment_data")]
    public ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentData? CardPaymentData { get; set; }

    /// <summary>Structured merchant information for nested-flow transfers.</summary>
    [JsonProperty("merchant_data")]
    public ConnectedAccountTransfersCreateRequestAdditionalInfoMerchantData? MerchantData { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Beneficiary's card details where the payment will be credited.</summary>
public class BatchTransfersAddItemsRequestItemsItemBeneficiaryCard
{
    /// <summary>Card brand.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Cardholder name.</summary>
    [JsonProperty("cardholder_name")]
    public string? CardholderName { get; set; }

    /// <summary>Card currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Expiry month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Expiry year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Tokenised card number, which can be retrieved from Airwallex beneficiary component.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}

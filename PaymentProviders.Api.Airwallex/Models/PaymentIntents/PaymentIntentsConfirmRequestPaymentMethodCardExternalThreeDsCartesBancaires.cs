using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Represents Cartes Bancaires-specific authentication data from an external 3D-Secure provider. Required when the merchant uses Cartes Bancaires with external 3DS.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCardExternalThreeDsCartesBancaires
{
    /// <summary>Cryptogram calculation algorithm used by the card issuer's ACS to calculate the authentication cryptogram (also known as <c>cavvAlgorithm</c>). Maps to the Cartes Bancaires message extension <c>CB-AVALGO</c>. Required when the merchant uses Cartes Bancaires with external 3DS.</summary>
    [JsonProperty("avalgo")]
    public string? Avalgo { get; set; }

    /// <summary>Exemption indicator returned from Cartes Bancaires in the ARes. Maps to the Cartes Bancaires message extension <c>CB-EXEMPTION</c>. Maximum length is 4 characters. Required when the merchant uses Cartes Bancaires with external 3DS.</summary>
    [JsonProperty("exemption")]
    public string? Exemption { get; set; }

    /// <summary>Transaction risk score returned from Cartes Bancaires in the ARes, a numeric string with a value from 0 to 99 (inclusive). Maps to the Cartes Bancaires message extension <c>CB-SCORE</c>. Required when the merchant uses Cartes Bancaires with external 3DS.</summary>
    [JsonProperty("score")]
    public string? Score { get; set; }
}

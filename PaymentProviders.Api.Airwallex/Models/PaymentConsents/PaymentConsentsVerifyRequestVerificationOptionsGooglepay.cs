using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Google pay information for verifying Payment Consent.</summary>
public class PaymentConsentsVerifyRequestVerificationOptionsGooglepay
{
    /// <summary>The alternative amount of verification if zero amount is not acceptable for the provider. The transaction of this amount should be reverted once the verification process finished. Must be greater than 0. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Currency of the initial Payment Intent to verify the Payment Consent. Three-letter ISO currency code. Must be a supported currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Authentication data from an external 3D-Secure provider (3RI for MIT subsequent transaction).</summary>
    [JsonProperty("external_three_ds")]
    public PaymentConsentsVerifyRequestVerificationOptionsGooglepayExternalThreeDs? ExternalThreeDs { get; set; }

    /// <summary>Set it to <c>FORCE_3DS</c> if you want to enforce 3DS with our 3DS provider. Set it to EXTERNAL_3DS if you want to use your own 3DS provider, in this case <c>payment_method_options.card.external_three_ds</c> should be provided in the confirm request. Set it to SKIP_3DS if you want to skip 3DS regardless of the risk score. <c>null</c> by default.</summary>
    [JsonProperty("three_ds_action")]
    public string? ThreeDsAction { get; set; }
}

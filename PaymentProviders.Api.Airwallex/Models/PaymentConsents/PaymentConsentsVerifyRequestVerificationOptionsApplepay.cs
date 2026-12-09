using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Apple pay information for verifying Payment Consent.</summary>
public class PaymentConsentsVerifyRequestVerificationOptionsApplepay
{
    /// <summary>The alternative amount of verification if zero amount is not acceptable for the provider. The transaction of this amount should be reverted once the verification process finished. Must be greater than 0. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Currency of the initial Payment Intent to verify the Payment Consent. Three-letter ISO 4217 currency code. Must be a supported currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}

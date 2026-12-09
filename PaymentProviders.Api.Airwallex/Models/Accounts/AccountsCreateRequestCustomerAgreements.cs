using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Agreements collected from the user, such as acceptance of terms and conditions, or opt in for marketing.</summary>
public class AccountsCreateRequestCustomerAgreements
{
    /// <summary>Consent to Airwallex collecting and processing the biometrics data (applicable if liveness check is conducted).</summary>
    [JsonProperty("agreed_to_biometrics_consent")]
    public bool? AgreedToBiometricsConsent { get; set; }

    /// <summary>Consent to Airwallex using the provided data, including consent for Airwallex to verify the identity of relevant individuals with Airwallex service providers and database owners in accordance with the Identity Verification Terms.</summary>
    [JsonProperty("agreed_to_data_usage")]
    public bool? AgreedToDataUsage { get; set; }

    /// <summary>Agreement to abide by the Airwallex terms and conditions.</summary>
    [JsonProperty("agreed_to_terms_and_conditions")]
    public bool? AgreedToTermsAndConditions { get; set; }

    /// <summary>Agreement to receive email from Airwallex on news, promotions, etc.</summary>
    [JsonProperty("opt_in_for_marketing")]
    public bool? OptInForMarketing { get; set; }

    /// <summary>Terms and conditions between Airwallex and the account holder.</summary>
    [JsonProperty("terms_and_conditions")]
    public AccountsCreateRequestCustomerAgreementsTermsAndConditions? TermsAndConditions { get; set; }
}

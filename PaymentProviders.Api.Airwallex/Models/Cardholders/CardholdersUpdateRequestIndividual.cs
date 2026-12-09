using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details about the cardholder. Only relevant for individual cardholder type.</summary>
public class CardholdersUpdateRequestIndividual
{
    /// <summary>Street address of the cardholder.</summary>
    [JsonProperty("address")]
    public CardholdersUpdateRequestIndividualAddress? Address { get; set; }

    /// <summary>For Canada entities only - By setting this field to yes you confirm that you have the express consent of this.</summary>
    [JsonProperty("cardholder_agreement_terms_consent_obtained")]
    public string? CardholderAgreementTermsConsentObtained { get; set; }

    /// <summary>The individual's date of birth, in the format <c>YYYY-MM-DD</c>.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Information of the individual's employers.</summary>
    [JsonProperty("employers")]
    public List<CardholdersUpdateRequestIndividualEmployersItem>? Employers { get; set; }

    /// <summary>By setting this field to <c>yes</c> you confirm that you have the express consent of this cardholder for Airwallex to perform name and sanction screening or any further identity verification if required.</summary>
    [JsonProperty("express_consent_obtained")]
    public string? ExpressConsentObtained { get; set; }

    /// <summary>Identification of the individual cardholder. This object is optional and is only required if name screening fails or if Airwallex deem necessary for your integration.</summary>
    [JsonProperty("identification")]
    public CardholdersUpdateRequestIndividualIdentification? Identification { get; set; }

    /// <summary>The full name of the Individual. Only characters in English are supported.</summary>
    [JsonProperty("name")]
    public CardholdersUpdateRequestIndividualName? Name { get; set; }

    /// <summary>The 2-letter ISO country code for the individual's nationality.</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>For Canada entities only - By setting this field to yes you confirm that you consent to paperless notifications. You agree to the Electronic Communications Consent Agreement which states that we may provide you with all disclosures, notices and other communications, about Airwallex's services including this Agreement and any further amendments, in electronic form.</summary>
    [JsonProperty("paperless_notification_consent_obtained")]
    public string? PaperlessNotificationConsentObtained { get; set; }

    /// <summary>For Canada entities only - By setting this field to yes you confirm that you consent to the terms of the Privacy Policy.</summary>
    [JsonProperty("privacy_policy_terms_consent_obtained")]
    public string? PrivacyPolicyTermsConsentObtained { get; set; }

    /// <summary>The tax identification number for the individual cardholder. Used for customs or regulatory reporting when required by the shipping destination. Format and requirements may differ by country.</summary>
    [JsonProperty("tax_identification_number")]
    public string? TaxIdentificationNumber { get; set; }
}

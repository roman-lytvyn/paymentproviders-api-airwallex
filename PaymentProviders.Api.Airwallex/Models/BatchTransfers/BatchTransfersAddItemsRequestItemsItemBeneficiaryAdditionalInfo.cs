using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information about the beneficiary.</summary>
public class BatchTransfersAddItemsRequestItemsItemBeneficiaryAdditionalInfo
{
    /// <summary>Category of business activity.</summary>
    [JsonProperty("business_area")]
    public string? BusinessArea { get; set; }

    /// <summary>Business phone number.</summary>
    [JsonProperty("business_phone_number")]
    public string? BusinessPhoneNumber { get; set; }

    /// <summary>Business registration number.</summary>
    [JsonProperty("business_registration_number")]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>The identifier that you use to identify a beneficiary, usually a unique identifier. This field can be used to link transfers or beneficiaries to other records such as tax form details for filing purposes.</summary>
    [JsonProperty("external_identifier")]
    public string? ExternalIdentifier { get; set; }

    /// <summary>Legal representative's personal bank account number used for declaration purposes. No funds will be sent to this account number.</summary>
    [JsonProperty("legal_rep_bank_account_number")]
    public string? LegalRepBankAccountNumber { get; set; }

    /// <summary>Legal representative first name in chinese.</summary>
    [JsonProperty("legal_rep_first_name_in_chinese")]
    public string? LegalRepFirstNameInChinese { get; set; }

    /// <summary>Legal representative id number.</summary>
    [JsonProperty("legal_rep_id_number")]
    public string? LegalRepIdNumber { get; set; }

    /// <summary>Legal representative last name in chinese.</summary>
    [JsonProperty("legal_rep_last_name_in_chinese")]
    public string? LegalRepLastNameInChinese { get; set; }

    /// <summary>Legal representative’s mobile number associated with their bank account.</summary>
    [JsonProperty("legal_rep_mobile_number")]
    public string? LegalRepMobileNumber { get; set; }

    /// <summary>Personal email.</summary>
    [JsonProperty("personal_email")]
    public string? PersonalEmail { get; set; }

    /// <summary>Beneficiary's first name in Chinese.</summary>
    [JsonProperty("personal_first_name_in_chinese")]
    public string? PersonalFirstNameInChinese { get; set; }

    /// <summary>Personal unique identifier number.</summary>
    [JsonProperty("personal_id_number")]
    public string? PersonalIdNumber { get; set; }

    /// <summary>Personal unique identifier type.</summary>
    [JsonProperty("personal_id_type")]
    public string? PersonalIdType { get; set; }

    /// <summary>Beneficiary's last name in Chinese.</summary>
    [JsonProperty("personal_last_name_in_chinese")]
    public string? PersonalLastNameInChinese { get; set; }

    /// <summary>Personal mobile number.</summary>
    [JsonProperty("personal_mobile_number")]
    public string? PersonalMobileNumber { get; set; }

    /// <summary>Account unique identifier of the recipient account used for payout processing. The account must be active and have <c>customer_agreements.terms_and_conditions.service_agreement_type</c> set to <c>RECIPIENT</c> (verify via Retrieve account details API).</summary>
    [JsonProperty("recipient_account_id")]
    public string? RecipientAccountId { get; set; }

    /// <summary>Security question. Required when the email address is not registered with Interac e-Transfer autodeposit.</summary>
    [JsonProperty("security_question")]
    public string? SecurityQuestion { get; set; }

    /// <summary>Security question answer. Required when the email address is not registered with Interac e-Transfer autodeposit.</summary>
    [JsonProperty("security_question_answer")]
    public string? SecurityQuestionAnswer { get; set; }
}

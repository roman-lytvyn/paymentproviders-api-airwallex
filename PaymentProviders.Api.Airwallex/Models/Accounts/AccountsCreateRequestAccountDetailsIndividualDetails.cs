using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Individual details including name, including name, address, face photo, and documents.</summary>
public class AccountsCreateRequestAccountDetailsIndividualDetails
{
    /// <summary>Information on how the account will be used, such as sending/receiving countries and monthly volume.</summary>
    [JsonProperty("account_usage")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsAccountUsage? AccountUsage { get; set; }

    /// <summary>Reference to uploaded identification document.</summary>
    [JsonProperty("attachments")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsAttachments? Attachments { get; set; }

    /// <summary>Birth date of the account user in YYYY-MM-DD format.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Information of the individual's employer.</summary>
    [JsonProperty("employer")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsEmployer? Employer { get; set; }

    /// <summary>Estimate of monthly income.</summary>
    [JsonProperty("estimated_monthly_income")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsEstimatedMonthlyIncome? EstimatedMonthlyIncome { get; set; }

    /// <summary>First name of the account user.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>First name of the account user (in ASCII characters only, e.g. romanization of non-Latin characters) Required if the first name, middle name or last name fields include non-ASCII characters.</summary>
    [JsonProperty("first_name_english")]
    public string? FirstNameEnglish { get; set; }

    /// <summary>Indicate whether the customer, close family member, or business partner holds public office.</summary>
    [JsonProperty("has_member_holding_public_office")]
    public bool? HasMemberHoldingPublicOffice { get; set; }

    /// <summary>Indicate whether the customer has been refused service from a financial institution due to ML/TF concerns.</summary>
    [JsonProperty("has_prior_financial_institution_refusal")]
    public bool? HasPriorFinancialInstitutionRefusal { get; set; }

    /// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card.</summary>
    [JsonProperty("identifications")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsIdentifications? Identifications { get; set; }

    /// <summary>Last name of the account user.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Last name of the account user (in ASCII characters only, e.g. romanization of non-Latin characters) Required if the first name, middle name or last name fields include non-ASCII characters.</summary>
    [JsonProperty("last_name_english")]
    public string? LastNameEnglish { get; set; }

    /// <summary>File id for live-photo of the individual.</summary>
    [JsonProperty("live_selfie_file_id")]
    public string? LiveSelfieFileId { get; set; }

    /// <summary>Middle name of the account user.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>Middle name of the account user. (in ASCII characters only, e.g. romanization of non-Latin characters) Required if the first name, middle name or last name fields include non-ASCII characters.</summary>
    [JsonProperty("middle_name_english")]
    public string? MiddleNameEnglish { get; set; }

    /// <summary>Nationality of the account user. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>Occupation of the individual person.</summary>
    /// <seealso cref="Occupation"/>
    [JsonProperty("occupation")]
    public string? Occupation { get; set; }

    /// <summary>Alias or other names of the individual person if different.</summary>
    [JsonProperty("other_names")]
    public List<AccountsCreateRequestAccountDetailsIndividualDetailsOtherNamesItem>? OtherNames { get; set; }

    /// <summary>Unique Id of this person. This field is only available when the account has passed KYC.</summary>
    [JsonProperty("person_id")]
    public string? PersonId { get; set; }

    /// <summary>Phone number of the account user, used for identity verification.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>File id of a photo of the individual holding their identification. Applicable only if specifically requested by Airwallex.</summary>
    [JsonProperty("photo_holding_identification_file_id")]
    public string? PhotoHoldingIdentificationFileId { get; set; }

    /// <summary>Address of the account user.</summary>
    [JsonProperty("residential_address")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsResidentialAddress? ResidentialAddress { get; set; }

    /// <summary>Address of the account user (in ASCII characters only, e.g. romanization of non-Latin characters) Required if the address field includes non-ASCII characters.</summary>
    [JsonProperty("residential_address_english")]
    public AccountsCreateRequestAccountDetailsIndividualDetailsResidentialAddressEnglish? ResidentialAddressEnglish { get; set; }
}

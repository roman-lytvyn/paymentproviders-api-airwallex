using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItem
{
    /// <summary>Reference to uploaded business person document. (For file upload instructions, refer to 'File Service API'.).</summary>
    [JsonProperty("attachments")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemAttachments? Attachments { get; set; }

    /// <summary>Birth date of the business person in YYYY-MM-DD format. Required for US accounts.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Email of the business person. Note: this field may not be visible in the embedded KYC component for all regions.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Required for submit. First name of the business person. 1–250 characters.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>First name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters). Required if first_name contains non-ASCII characters.</summary>
    [JsonProperty("first_name_english")]
    public string? FirstNameEnglish { get; set; }

    /// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card. Required for all persons except director-only persons in AU/NZ, or when deferred identity verification is enabled.</summary>
    [JsonProperty("identifications")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentifications? Identifications { get; set; }

    /// <summary>Job title of the business person within the business.</summary>
    [JsonProperty("job_title")]
    public string? JobTitle { get; set; }

    /// <summary>Required for submit. Last name of the business person. 1–250 characters.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Last name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters). Required if last_name contains non-ASCII characters.</summary>
    [JsonProperty("last_name_english")]
    public string? LastNameEnglish { get; set; }

    /// <summary>File id for live-photo of the individual.</summary>
    [JsonProperty("live_selfie_file_id")]
    public string? LiveSelfieFileId { get; set; }

    /// <summary>Middle name of the business person.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>Middle name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters). Required if middle_name contains non-ASCII characters.</summary>
    [JsonProperty("middle_name_english")]
    public string? MiddleNameEnglish { get; set; }

    /// <summary>Nationality of the business person. (2-letter ISO 3166-2 country code) Required for all persons except director-only persons in AU/NZ.</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>Read-only. Unique Id of this person. Returned in responses after the person is created. Include this field when updating existing persons (API version 2023-06-01+) to update the correct record; omitting it creates a new person.</summary>
    [JsonProperty("person_id")]
    public string? PersonId { get; set; }

    /// <summary>A valid phone number for the business person. Note: this field may not be visible in the embedded KYC component for all regions.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Residential address of the business person. Required for all persons except director-only persons in AU/NZ.</summary>
    [JsonProperty("residential_address")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemResidentialAddress? ResidentialAddress { get; set; }

    /// <summary>Required for submit. Roles of the business person. At least one role must be specified. Allowed values: <c>AUTHORISED_PERSON</c>, <c>BENEFICIAL_OWNER</c>, <c>CONTROLLING_PERSON</c>, <c>DIRECTOR</c>, <c>LEGAL_REPRESENTATIVE</c>, <c>SIGNATORY</c>. A maximum of one person can hold AUTHORISED_PERSON, CONTROLLING_PERSON, or LEGAL_REPRESENTATIVE. The order is not guaranteed in response.</summary>
    /// <seealso cref="Roles"/>
    [JsonProperty("roles")]
    public List<string>? Roles { get; set; }
}

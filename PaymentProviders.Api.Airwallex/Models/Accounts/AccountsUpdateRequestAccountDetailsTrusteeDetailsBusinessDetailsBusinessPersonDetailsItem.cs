using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItem
{
    /// <summary>Reference to uploaded business person document. (For file upload instructions, refer to 'File Service API'.).</summary>
    [JsonProperty("attachments")]
    public AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemAttachments? Attachments { get; set; }

    /// <summary>Birth date of the business person in YYYY-MM-DD format.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Email of the business person.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>First name of the business person.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>First name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("first_name_english")]
    public string? FirstNameEnglish { get; set; }

    /// <summary>Details of the business person for identity verification, such as a passport, driver's license, or other government-issued unique identifier card.</summary>
    [JsonProperty("identifications")]
    public AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemIdentifications? Identifications { get; set; }

    /// <summary>Job title of the business person within the business.</summary>
    [JsonProperty("job_title")]
    public string? JobTitle { get; set; }

    /// <summary>Last name of the business person.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Last name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("last_name_english")]
    public string? LastNameEnglish { get; set; }

    /// <summary>File id for live-photo of the individual.</summary>
    [JsonProperty("live_selfie_file_id")]
    public string? LiveSelfieFileId { get; set; }

    /// <summary>Middle name of the business person.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>Middle name of the business person (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("middle_name_english")]
    public string? MiddleNameEnglish { get; set; }

    /// <summary>Nationality of the business person. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    /// <summary>Unique Id of this person. This field is only available when the account has passed KYC.</summary>
    [JsonProperty("person_id")]
    public string? PersonId { get; set; }

    /// <summary>A valid phone number for the business person.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Address where the business is registered.</summary>
    [JsonProperty("residential_address")]
    public AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItemResidentialAddress? ResidentialAddress { get; set; }

    /// <summary>Roles of the business person. Any of <c>AUTHORISED_PERSON</c>, <c>BENEFICIAL_OWNER</c>, <c>CONTROLLING_PERSON</c>, <c>DIRECTOR</c>, <c>LEGAL_REPRESENTATIVE</c>, <c>SIGNATORY</c>. The order is not guaranteed in response.</summary>
    /// <seealso cref="Roles"/>
    [JsonProperty("roles")]
    public List<string>? Roles { get; set; }
}

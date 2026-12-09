using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateRequestAccountDetailsTrusteeDetailsIndividualDetailsItem
{
    /// <summary>Address where the business is registered.</summary>
    [JsonProperty("address")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAddress? Address { get; set; }

    /// <summary>Reference to uploaded identification document. (For file upload instructions, refer to 'File Service API'.).</summary>
    [JsonProperty("attachments")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsIndividualDetailsItemAttachments? Attachments { get; set; }

    /// <summary>Birth date of the trustee in YYYY-MM-DD format.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>First name of the trustee.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>First name of the trustee (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("first_name_english")]
    public string? FirstNameEnglish { get; set; }

    /// <summary>Driver's license card number (not driver's license number) the trustee can provide.</summary>
    [JsonProperty("identification_drivers_license_version")]
    public string? IdentificationDriversLicenseVersion { get; set; }

    /// <summary>Identification number the trustee can provide.</summary>
    [JsonProperty("identification_number")]
    public string? IdentificationNumber { get; set; }

    /// <summary>Identification type the trustee can provide.</summary>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Last name of the trustee.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }

    /// <summary>Last name of the trustee (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("last_name_english")]
    public string? LastNameEnglish { get; set; }

    /// <summary>Nationality of the trustee. (2-letter ISO 3166-2 country code).</summary>
    [JsonProperty("nationality")]
    public string? Nationality { get; set; }
}

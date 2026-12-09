using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimary
{
    /// <summary>Driver's license.</summary>
    [JsonProperty("drivers_license")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryDriversLicense? DriversLicense { get; set; }

    /// <summary>Type of identification.</summary>
    /// <seealso cref="AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryIdentificationType"/>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Country issuing the document. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Medicare card.</summary>
    [JsonProperty("medicare_card")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryMedicareCard? MedicareCard { get; set; }

    /// <summary>Passport.</summary>
    [JsonProperty("passport")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryPassport? Passport { get; set; }

    /// <summary>Personal unique identifier.</summary>
    [JsonProperty("personal_id")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryPersonalId? PersonalId { get; set; }

    /// <summary>Tax unique identifier.</summary>
    [JsonProperty("tax_id")]
    public AccountsUpdateRequestAccountDetailsIndividualDetailsIdentificationsPrimaryTaxId? TaxId { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class IndividualIdDocumentation
{
    /// <summary>Driver's license.</summary>
    [JsonProperty("drivers_license")]
    public IndividualDriverLicence? DriversLicense { get; set; }

    /// <summary>Type of identification.</summary>
    /// <seealso cref="IndividualIdDocumentationIdentificationType"/>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Country issuing the document. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Medicare card.</summary>
    [JsonProperty("medicare_card")]
    public IndividualMedicareCard? MedicareCard { get; set; }

    /// <summary>Passport.</summary>
    [JsonProperty("passport")]
    public IndividualPassport? Passport { get; set; }

    /// <summary>Personal unique identifier.</summary>
    [JsonProperty("personal_id")]
    public IndividualPersonalId? PersonalId { get; set; }

    /// <summary>Tax unique identifier.</summary>
    [JsonProperty("tax_id")]
    public IndividualTaxId? TaxId { get; set; }
}

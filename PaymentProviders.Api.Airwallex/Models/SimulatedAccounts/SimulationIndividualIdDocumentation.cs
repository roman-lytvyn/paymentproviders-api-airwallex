using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationIndividualIdDocumentation
{
    /// <summary>Driver's license.</summary>
    [JsonProperty("drivers_license")]
    public SimulationIndividualDriverLicence? DriversLicense { get; set; }

    /// <summary>Type of identification.</summary>
    /// <seealso cref="SimulationIndividualIdDocumentationIdentificationType"/>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Country issuing the document. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Medicare card.</summary>
    [JsonProperty("medicare_card")]
    public SimulationIndividualMedicareCard? MedicareCard { get; set; }

    /// <summary>Passport.</summary>
    [JsonProperty("passport")]
    public SimulationIndividualPassport? Passport { get; set; }

    /// <summary>Personal unique identifier.</summary>
    [JsonProperty("personal_id")]
    public SimulationIndividualPersonalId? PersonalId { get; set; }

    /// <summary>Tax unique identifier.</summary>
    [JsonProperty("tax_id")]
    public SimulationIndividualTaxId? TaxId { get; set; }
}

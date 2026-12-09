using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details about the cardholder. Only relevant for individual cardholder type.</summary>
public class NonPciIndividual
{
    /// <summary>Address of the cardholder.</summary>
    [JsonProperty("address")]
    public NonPciAddress? Address { get; set; }

    /// <summary>The individual's date of birth, in the format <c>YYYY-MM-DD</c>.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Information of the individual's employers.</summary>
    [JsonProperty("employers")]
    public List<NonPciEmployer>? Employers { get; set; }

    /// <summary>The full name of the Individual. Only characters in English are supported.</summary>
    [JsonProperty("name")]
    public NonPciCardholderName? Name { get; set; }

    /// <summary>The tax identification number for the individual cardholder. Used for customs or regulatory reporting when required by the shipping destination. Format and requirements may differ by country.</summary>
    [JsonProperty("tax_identification_number")]
    public string? TaxIdentificationNumber { get; set; }
}

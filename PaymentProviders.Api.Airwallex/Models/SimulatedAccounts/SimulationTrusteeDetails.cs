using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details identifying the trustee of the business.</summary>
public class SimulationTrusteeDetails
{
    /// <summary>Business details including the type of business, primary place of business, and industry type.</summary>
    [JsonProperty("business_details")]
    public SimulationTrusteeBusiness? BusinessDetails { get; set; }

    /// <summary>Individual details including name, including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public List<SimulationTrusteeIndividual>? IndividualDetails { get; set; }

    /// <summary>Type of trustee. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="SimulationTrusteeDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }
}

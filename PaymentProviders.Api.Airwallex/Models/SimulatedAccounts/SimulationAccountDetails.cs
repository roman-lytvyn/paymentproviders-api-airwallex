using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Relevant information associated with Airwallex account specified in the request.</summary>
public class SimulationAccountDetails
{
    /// <summary>Supplementary Materials.</summary>
    [JsonProperty("attachments")]
    public SimulationSupplementaryMaterials? Attachments { get; set; }

    /// <summary>Business details including the type of business, primary place of business and industry type.</summary>
    [JsonProperty("business_details")]
    public SimulationBusinessDetails? BusinessDetails { get; set; }

    /// <summary>Details identifying the related persons of the business.</summary>
    [JsonProperty("business_person_details")]
    public List<SimulationBusinessPersonDetail>? BusinessPersonDetails { get; set; }

    /// <summary>Individual details including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public SimulationIndividualDetails? IndividualDetails { get; set; }

    /// <summary>Legal Entity unique identifier of the account.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Type of account. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="SimulationAccountDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for.</summary>
    [JsonProperty("store_details")]
    public AirwallexSimulationStoreDetails? StoreDetails { get; set; }

    /// <summary>Details identifying the trustee of the business.</summary>
    [JsonProperty("trustee_details")]
    public SimulationTrusteeDetails? TrusteeDetails { get; set; }
}

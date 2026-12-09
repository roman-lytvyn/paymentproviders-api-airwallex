using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Only applicable for SELF_MANAGED_SUPER_FUND business structure, information about the trustee which can be a business or an individual.</summary>
public class TrusteeDetails
{
    /// <summary>Business details including the type of business, primary place of business, and industry type.</summary>
    [JsonProperty("business_details")]
    public TrusteeBusiness? BusinessDetails { get; set; }

    /// <summary>Individual details including name, including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public List<TrusteeIndividual>? IndividualDetails { get; set; }

    /// <summary>Type of trustee. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="TrusteeDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }
}

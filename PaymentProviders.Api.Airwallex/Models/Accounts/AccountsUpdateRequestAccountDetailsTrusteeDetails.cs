using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details identifying the trustees. Only for SELF_MANAGED_SUPER_FUND business structure.</summary>
public class AccountsUpdateRequestAccountDetailsTrusteeDetails
{
    /// <summary>Business details including the type of business, primary place of business, and industry type.</summary>
    [JsonProperty("business_details")]
    public AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetails? BusinessDetails { get; set; }

    /// <summary>Individual details including name, including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public List<AccountsUpdateRequestAccountDetailsTrusteeDetailsIndividualDetailsItem>? IndividualDetails { get; set; }

    /// <summary>Type of trustee. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="AccountsUpdateRequestAccountDetailsTrusteeDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }
}

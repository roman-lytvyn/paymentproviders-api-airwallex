using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Relevant information associated with Airwallex account specified in the request.</summary>
public class AccountDetails
{
    /// <summary>Supplementary Materials.</summary>
    [JsonProperty("attachments")]
    public SupplementaryMaterials? Attachments { get; set; }

    /// <summary>Business details including the type of business, primary place of business and industry type.</summary>
    [JsonProperty("business_details")]
    public BusinessDetails? BusinessDetails { get; set; }

    /// <summary>Details identifying the related persons of the business. Each object represents an individual associated with the business (e.g., beneficial owner, director, authorized person). Validation timing: Most fields are accepted during an update call regardless of completeness. However, all fields marked as required below must be populated before the account can be submitted for KYC review via the Submit endpoint or the embedded KYC component. Role requirements by country: The array must collectively include at least one person for each required role: GB requires AUTHORISED_PERSON + BENEFICIAL_OWNER + DIRECTOR; US requires AUTHORISED_PERSON + BENEFICIAL_OWNER + DIRECTOR or CONTROLLING_PERSON; CN requires AUTHORISED_PERSON + BENEFICIAL_OWNER + LEGAL_REPRESENTATIVE; all other countries require AUTHORISED_PERSON + BENEFICIAL_OWNER. Prefill behavior: Data saved via this API is automatically prefilled in the embedded KYC component. For a person to appear in the KYC form, the <c>roles</c> field must be populated with at least one valid role. We recommend including <c>first_name</c>, <c>last_name</c>, and <c>roles</c> as the minimum payload for a visible, identifiable person entry.</summary>
    [JsonProperty("business_person_details")]
    public List<BusinessPersonDetail>? BusinessPersonDetails { get; set; }

    /// <summary>Individual details including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public IndividualDetails? IndividualDetails { get; set; }

    /// <summary>Legal Entity unique identifier of the account.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Type of account. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="AccountDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for.</summary>
    [JsonProperty("store_details")]
    public StoreDetails? StoreDetails { get; set; }

    /// <summary>Details identifying the trustee of the business.</summary>
    [JsonProperty("trustee_details")]
    public TrusteeDetails? TrusteeDetails { get; set; }
}

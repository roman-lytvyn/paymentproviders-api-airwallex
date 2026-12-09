using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Relevant information associated with Airwallex account.</summary>
public class AccountsCreateRequestAccountDetails
{
    /// <summary>Supplementary files gathered during onboarding. May contain supplementary materials for BusinessEntity and BusinessPersons (UBO, etc).</summary>
    [JsonProperty("attachments")]
    public AccountsCreateRequestAccountDetailsAttachments? Attachments { get; set; }

    /// <summary>General information about the business, such as its name, address, and other relevant details.</summary>
    [JsonProperty("business_details")]
    public AccountsCreateRequestAccountDetailsBusinessDetails? BusinessDetails { get; set; }

    /// <summary>Information about the individuals that own or have a controlling interest in the business, or are authorized to act on behalf of the business. This list doesn't support partial update (i.e. one person of many), you need to pass the entire list for a successful update.</summary>
    [JsonProperty("business_person_details")]
    public List<AccountsCreateRequestAccountDetailsBusinessPersonDetailsItem>? BusinessPersonDetails { get; set; }

    /// <summary>Individual details including name, including name, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public AccountsCreateRequestAccountDetailsIndividualDetails? IndividualDetails { get; set; }

    /// <summary>Legal Entity unique identifier of the account. If not provided, new Legal Entity will be created.</summary>
    [JsonProperty("legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Type of account. Defaults to <c>BUSINESS</c>.</summary>
    /// <seealso cref="AccountsCreateRequestAccountDetailsLegalEntityType"/>
    [JsonProperty("legal_entity_type")]
    public string? LegalEntityType { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for. For store field validation and error codes, see store detail requirements.</summary>
    [JsonProperty("store_details")]
    public AccountsCreateRequestAccountDetailsStoreDetails? StoreDetails { get; set; }

    /// <summary>Only applicable for SELF_MANAGED_SUPER_FUND business structure, information about the trustee which can be a business or an individual.</summary>
    [JsonProperty("trustee_details")]
    public AccountsCreateRequestAccountDetailsTrusteeDetails? TrusteeDetails { get; set; }
}

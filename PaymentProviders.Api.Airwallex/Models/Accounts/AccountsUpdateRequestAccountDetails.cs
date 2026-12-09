using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Relevant information associated with Airwallex account.</summary>
public class AccountsUpdateRequestAccountDetails
{
    /// <summary>Business details including the type of business, primary place of business and industry type.</summary>
    [JsonProperty("business_details")]
    public AccountsUpdateRequestAccountDetailsBusinessDetails? BusinessDetails { get; set; }

    /// <summary>Details identifying the related persons of the business. Each object represents an individual associated with the business (e.g., beneficial owner, director, authorized person). Validation timing: Most fields are accepted during an update call regardless of completeness. However, all fields marked as required below must be populated before the account can be submitted for KYC review via the Submit endpoint or the embedded KYC component. Role requirements by country: The array must collectively include at least one person for each required role: GB requires AUTHORISED_PERSON + BENEFICIAL_OWNER + DIRECTOR; US requires AUTHORISED_PERSON + BENEFICIAL_OWNER + DIRECTOR or CONTROLLING_PERSON; CN requires AUTHORISED_PERSON + BENEFICIAL_OWNER + LEGAL_REPRESENTATIVE; all other countries require AUTHORISED_PERSON + BENEFICIAL_OWNER. Prefill behavior: Data saved via this API is automatically prefilled in the embedded KYC component. For a person to appear in the KYC form, the <c>roles</c> field must be populated with at least one valid role. We recommend including <c>first_name</c>, <c>last_name</c>, and <c>roles</c> as the minimum payload for a visible, identifiable person entry.</summary>
    [JsonProperty("business_person_details")]
    public List<AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItem>? BusinessPersonDetails { get; set; }

    /// <summary>Individual details including name, date of birth, address, face photo, and documents.</summary>
    [JsonProperty("individual_details")]
    public AccountsUpdateRequestAccountDetailsIndividualDetails? IndividualDetails { get; set; }

    /// <summary>Relevant information associated with the store you are applying payment solutions for. For store field validation and error codes, see store detail requirements.</summary>
    [JsonProperty("store_details")]
    public AccountsUpdateRequestAccountDetailsStoreDetails? StoreDetails { get; set; }

    /// <summary>Details identifying the trustees. Only for SELF_MANAGED_SUPER_FUND business structure.</summary>
    [JsonProperty("trustee_details")]
    public AccountsUpdateRequestAccountDetailsTrusteeDetails? TrusteeDetails { get; set; }
}

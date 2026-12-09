using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsCreateRequest
{
    /// <summary>Relevant information associated with Airwallex account.</summary>
    [JsonProperty("account_details")]
    public AccountsCreateRequestAccountDetails? AccountDetails { get; set; }

    /// <summary>Agreements collected from the user, such as acceptance of terms and conditions, or opt in for marketing.</summary>
    [JsonProperty("customer_agreements")]
    public AccountsCreateRequestCustomerAgreements? CustomerAgreements { get; set; }

    /// <summary>The identifier that the platform uses to identify a merchant, usually a unique merchant identifier.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>A set of key-value pairs that you can attach to an Account object. This can be useful for storing additional information about the account in a structured format. You can specify up to 5 keys, with key names up to 20 characters long and values up to 150 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Optional human-friendly account name.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Contact information for the the primary contact of the Airwallex specified account. It is required to provide at least one form of contact information.</summary>
    [JsonProperty("primary_contact")]
    public AccountsCreateRequestPrimaryContact? PrimaryContact { get; set; }
}

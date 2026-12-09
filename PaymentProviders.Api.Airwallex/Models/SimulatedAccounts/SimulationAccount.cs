using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationAccount
{
    /// <summary>Relevant information associated with Airwallex account specified in the request.</summary>
    [JsonProperty("account_details")]
    public SimulationAccountDetails? AccountDetails { get; set; }

    /// <summary>Time the account was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Agreements collected from the user, such as acceptance of terms and conditions, or opt in for marketing.</summary>
    [JsonProperty("customer_agreements")]
    public SimulationCustomerAgreements? CustomerAgreements { get; set; }

    /// <summary>Airwallex account unique identifier. Once this new account is created, it will be connected to your account and becomes the key value you communicate with Airwallex for any activities in the future.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The identifier that the platform uses to identify a merchant, usually a unique merchant identifier.</summary>
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    /// <summary>A set of key-value pairs that you can attach to an Account object. This can be useful for storing additional information about the account in a structured format.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Further information required in order to proceed with this account.</summary>
    [JsonProperty("next_action")]
    public SimulationNextAction? NextAction { get; set; }

    /// <summary>Optional human-friendly account name.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Contact information for the primary contact of the Airwallex specified account.</summary>
    [JsonProperty("primary_contact")]
    public SimulationPrimaryContact? PrimaryContact { get; set; }

    /// <summary>The reactivate details for ACTIVE account with reactivation history.</summary>
    [JsonProperty("reactivate_details")]
    public SimulationReactivateDetail? ReactivateDetails { get; set; }

    /// <summary>Further information required in order to proceed with this account.</summary>
    [JsonProperty("requirements")]
    public SimulationAccountRequirement? Requirements { get; set; }

    /// <summary>Status of the account. One of <c>CREATED</c>, <c>SUBMITTED</c>, <c>ACTION_REQUIRED</c>, <c>ACTIVE</c>, <c>SUSPENDED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The suspend details for SUSPENDED account.</summary>
    [JsonProperty("suspend_details")]
    public List<SimulationSuspendDetail>? SuspendDetails { get; set; }

    /// <summary>Information on whether the response contains complete or PII excluded data.</summary>
    [JsonProperty("view_type")]
    public string? ViewType { get; set; }
}

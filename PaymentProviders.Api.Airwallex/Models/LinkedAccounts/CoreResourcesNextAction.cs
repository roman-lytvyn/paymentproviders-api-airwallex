using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the next action to be taken to activate the Linked Account. For all statuses other than REQUIRES_ACTION, will return as null.</summary>
public class CoreResourcesNextAction
{
    [JsonProperty("candidate_accounts")]
    public List<CandidateAccount>? CandidateAccounts { get; set; }

    /// <summary>Number of microdeposits sent to the linked bank account.</summary>
    [JsonProperty("micro_deposit_count")]
    public long? MicroDepositCount { get; set; }

    /// <summary>Remaining attempts you have to enter the correct microdeposit amount. When this becomes 0, account status will update to FAILED.</summary>
    [JsonProperty("remaining_attempts")]
    public long? RemainingAttempts { get; set; }

    /// <summary>Type of action to be taken.</summary>
    /// <seealso cref="CoreResourcesNextActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The verification type that should be taken to refresh the Linked Account authentication.</summary>
    /// <seealso cref="CoreResourcesNextActionVerificationType"/>
    [JsonProperty("verification_type")]
    public string? VerificationType { get; set; }
}

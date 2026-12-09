using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class LinkedAccountsConfirmRequest
{
    /// <summary>Account identity come from candidate_accounts.</summary>
    [JsonProperty("account_identity")]
    public string? AccountIdentity { get; set; }
}

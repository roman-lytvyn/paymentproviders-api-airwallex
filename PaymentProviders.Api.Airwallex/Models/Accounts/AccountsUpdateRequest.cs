using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequest
{
    /// <summary>Relevant information associated with Airwallex account.</summary>
    [JsonProperty("account_details")]
    public AccountsUpdateRequestAccountDetails? AccountDetails { get; set; }

    /// <summary>A set of key-value pairs that you can attach to an Account object. This can be useful for storing additional information about the account in a structured format. You can specify up to 5 keys, with key names up to 20 characters long and values up to 150 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Optional human-friendly account name.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }
}

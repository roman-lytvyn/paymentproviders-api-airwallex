using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UserAuthorizationRespond
{
    /// <summary>Unique id for the authorization.</summary>
    [JsonProperty("authorization_id")]
    public string? AuthorizationId { get; set; }

    /// <summary>Card id for the authorization.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>User Response to authorization.</summary>
    [JsonProperty("cardholder_decision")]
    public string? CardholderDecision { get; set; }
}

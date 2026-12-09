using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TerminalsCreateRequest
{
    /// <summary>The activation code read from the terminal.</summary>
    [JsonProperty("activation_code")]
    public string? ActivationCode { get; set; }

    /// <summary>Airwallex assigned account identifier of the connected entity(another account which is linked with platform). It is to be used by the platform to indicate the connected entity in the transaction where platform is the owner of transaction. Notice: This can not be used with x-on-behalf-of header together.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Nickname of the Terminal.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

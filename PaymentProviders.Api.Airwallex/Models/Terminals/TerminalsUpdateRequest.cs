using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TerminalsUpdateRequest
{
    /// <summary>Nickname of the Terminal.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

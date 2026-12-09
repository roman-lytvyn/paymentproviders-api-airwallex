using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TerminalsResetPasswordRequest
{
    /// <summary>Terminal password type admin - The terminal admin password. refund - The terminal refund password.</summary>
    [JsonProperty("password_type")]
    public string? PasswordType { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

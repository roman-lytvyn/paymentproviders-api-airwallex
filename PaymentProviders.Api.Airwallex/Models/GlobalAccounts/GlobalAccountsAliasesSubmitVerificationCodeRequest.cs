using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsAliasesSubmitVerificationCodeRequest
{
    /// <summary>The verification code sent by Airwallex to complete the alias creation.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationReasonForDuplicateAccountRequired
{
    /// <summary>Error code for what caused this requirement.</summary>
    /// <seealso cref="SimulationReasonForDuplicateAccountRequiredErrorCode"/>
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    /// <summary>Information on requirement when the account appears to be a duplicate.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}

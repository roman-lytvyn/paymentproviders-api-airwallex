using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The result of micro deposit.</summary>
public class MicroDepositResult
{
    /// <summary>The status of micro_deposit.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}

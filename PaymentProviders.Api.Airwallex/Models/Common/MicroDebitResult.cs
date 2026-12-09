using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The result of micro debit.</summary>
public class MicroDebitResult
{
    /// <summary>The status of micro_debit.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}

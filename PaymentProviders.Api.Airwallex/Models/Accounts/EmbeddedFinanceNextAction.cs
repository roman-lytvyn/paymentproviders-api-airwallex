using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Further information required in order to proceed with this account.</summary>
public class EmbeddedFinanceNextAction
{
    /// <summary>Code that describes what to do next when status is ACTION_REQUIRED.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class BankItem
{
    /// <summary>Name of the financial institution.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>Routing code of the financial institution.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}

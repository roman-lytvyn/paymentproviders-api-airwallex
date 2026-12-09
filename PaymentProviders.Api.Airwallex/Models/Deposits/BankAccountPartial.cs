using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Partial bank information.</summary>
public class BankAccountPartial
{
    /// <summary>Financial account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Routing code type.</summary>
    [JsonProperty("account_routing_type1")]
    public string? AccountRoutingType1 { get; set; }

    /// <summary>Routing code sub type.</summary>
    [JsonProperty("account_routing_type2")]
    public string? AccountRoutingType2 { get; set; }

    /// <summary>Routing code type value.</summary>
    [JsonProperty("account_routing_value1")]
    public string? AccountRoutingValue1 { get; set; }

    /// <summary>Routing code sub type value.</summary>
    [JsonProperty("account_routing_value2")]
    public string? AccountRoutingValue2 { get; set; }
}

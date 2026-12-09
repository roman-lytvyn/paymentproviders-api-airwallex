using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsCreateRequestRequiredFeaturesItem
{
    /// <summary>Currency of the global account (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Transfer method in which a deposit can be received for the specified currency. Possible transfer methods are: <c>LOCAL</c>, <c>SWIFT</c>. Not applicable for stablecoin global accounts — field is absent from JSON for stablecoin entries.</summary>
    [JsonProperty("transfer_method")]
    public string? TransferMethod { get; set; }
}

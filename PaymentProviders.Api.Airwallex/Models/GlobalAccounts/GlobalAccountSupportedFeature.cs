using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountSupportedFeature
{
    /// <summary>Alias types that can be registered with the local clearing system via Create alias.</summary>
    /// <seealso cref="GlobalAccountSupportedFeatureAliasTypes"/>
    [JsonProperty("alias_types")]
    public List<string>? AliasTypes { get; set; }

    /// <summary>Currency of the global account (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Supported local clearing system.</summary>
    /// <seealso cref="GlobalAccountSupportedFeatureLocalClearingSystem"/>
    [JsonProperty("local_clearing_system")]
    public string? LocalClearingSystem { get; set; }

    /// <summary>Routing information.</summary>
    [JsonProperty("routing_codes")]
    public List<ClientRoutingCode>? RoutingCodes { get; set; }

    /// <summary>Transfer method in which a deposit can be received or a direct debit can be initiated. Not applicable for stablecoin global accounts — field is absent from JSON for stablecoin entries.</summary>
    /// <seealso cref="GlobalAccountSupportedFeatureTransferMethod"/>
    [JsonProperty("transfer_method")]
    public string? TransferMethod { get; set; }

    /// <summary>Type of the supported feature.</summary>
    /// <seealso cref="GlobalAccountSupportedFeatureType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

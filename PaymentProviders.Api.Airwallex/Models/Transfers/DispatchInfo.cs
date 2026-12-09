using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional details populated after the transaction is sent to Airwallex's downstream for processing. Only available for some transfer methods - see Product Docs for details.</summary>
public class DispatchInfo
{
    /// <summary>A reference ID to track a transfer after it's dispatched from Airwallex. For stablecoin transfers, this is the on-chain transaction hash.</summary>
    [JsonProperty("external_reference")]
    public string? ExternalReference { get; set; }

    /// <summary>The definition of the <c>external_reference</c> in the payment system. Possible values include <c>NETWORK_TRANSACTION_ID</c> for stablecoin transfers (blockchain transaction hash).</summary>
    [JsonProperty("external_reference_type")]
    public string? ExternalReferenceType { get; set; }
}

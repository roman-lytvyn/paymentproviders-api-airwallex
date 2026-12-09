using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsConfirmRequestFundsSplitDataItem
{
    /// <summary>Amount of this split. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The destination that the money is splitting to. The value could be either: - a connected account ID. Used to split funds when collecting payments directly - a platform account ID. Used to split funds when collecting payments on behalf of connected accounts If a value is not specified, the destination will be as specified in the Payment Intent.</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }
}

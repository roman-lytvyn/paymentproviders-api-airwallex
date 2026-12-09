using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationRefundDetails
{
    /// <summary>The acquirer reference number of Refund.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Refund unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}

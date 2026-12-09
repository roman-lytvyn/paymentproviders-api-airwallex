using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class UploadedOrder
{
    /// <summary>Unique identifier of the uploaded order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}

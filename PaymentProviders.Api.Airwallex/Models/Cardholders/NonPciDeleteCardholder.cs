using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciDeleteCardholder
{
    /// <summary>Unique Identifier for the cardholder.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>Will be set to true if the cardholder was deleted successfully.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }
}

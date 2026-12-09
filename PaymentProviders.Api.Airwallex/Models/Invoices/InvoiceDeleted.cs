using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class InvoiceDeleted
{
    /// <summary>Indicates whether the delete command was executed successfully.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>ID of the Invoice object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}

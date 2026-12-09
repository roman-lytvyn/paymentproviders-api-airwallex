using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CreditNoteDeleted
{
    /// <summary>Indicates whether the delete command was executed successfully.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>ID of the Credit Note object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}

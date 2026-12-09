using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ExpenseAccountingFieldSelectionsItem
{
    /// <summary>Unique identifier of the merchant associated with this expense.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>Type of accounting field.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Name of the accounting field in the ERP software. This field is not populated for merchant accounting field selections.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>External unique identifier of the accounting field value in the ERP.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Name of the accounting field value in the ERP.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Name of the accounting field value displayed in Airwallex.</summary>
    [JsonProperty("value_label")]
    public string? ValueLabel { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Selectable value for a custom accounting field used when coding Airwallex Spend transactions.</summary>
public class AccountingFieldValue
{
    /// <summary>Unique identifier of the accounting field value.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the parent accounting field.</summary>
    [JsonProperty("accounting_field_id")]
    public string? AccountingFieldId { get; set; }

    /// <summary>Accounting field value name.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Airwallex display name for the accounting field value.</summary>
    [JsonProperty("value_label")]
    public string? ValueLabel { get; set; }

    /// <summary>External ID from the accounting system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Legal entity IDs to which this accounting field value applies. Omit this field when it applies to all legal entities.</summary>
    [JsonProperty("legal_entity_ids")]
    public List<string>? LegalEntityIds { get; set; }

    /// <summary>Status of an Accounting resource used in Airwallex Spend.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Time at which the accounting field value was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time at which the accounting field value was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

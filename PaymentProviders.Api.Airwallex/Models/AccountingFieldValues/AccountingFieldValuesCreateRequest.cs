using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountingFieldValuesCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. Generate a random UUID to prevent accidental duplication.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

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
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TaxCodesCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. Generate a random UUID to prevent accidental duplication.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Tax code name as defined in the accounting system.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Tax rate value as a decimal percentage.</summary>
    [JsonProperty("rate_percent")]
    public string? RatePercent { get; set; }

    /// <summary>Airwallex display name for the tax code.</summary>
    [JsonProperty("value_label")]
    public string? ValueLabel { get; set; }

    /// <summary>External ID from the accounting system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Legal entity IDs to which this tax code applies. Omit this field when it applies to all legal entities.</summary>
    [JsonProperty("legal_entity_ids")]
    public List<string>? LegalEntityIds { get; set; }
}

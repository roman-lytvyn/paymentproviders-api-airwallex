using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tax code that can be selected when coding Airwallex Spend transactions.</summary>
public class TaxCode
{
    /// <summary>Unique identifier of the tax code.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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

    /// <summary>Status of an Accounting resource used in Airwallex Spend.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Time at which the tax code was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time at which the tax code was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

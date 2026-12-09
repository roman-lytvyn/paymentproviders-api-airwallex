using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>General Ledger (GL) account that can be selected when coding Airwallex Spend transactions.</summary>
public class GLAccount
{
    /// <summary>Unique identifier of the general ledger account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>General ledger account code.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>General ledger account name.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>Airwallex display name for the general ledger account.</summary>
    [JsonProperty("value_label")]
    public string? ValueLabel { get; set; }

    /// <summary>External ID from the accounting system.</summary>
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    /// <summary>Legal entity IDs to which this general ledger account applies. Omit this field when it applies to all legal entities.</summary>
    [JsonProperty("legal_entity_ids")]
    public List<string>? LegalEntityIds { get; set; }

    /// <summary>Status of an Accounting resource used in Airwallex Spend.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Time at which the general ledger account was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time at which the general ledger account was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

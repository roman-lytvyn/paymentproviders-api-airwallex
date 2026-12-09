using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GeneralLedgerAccountsCreateGLAccountRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. Generate a random UUID to prevent accidental duplication.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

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
}

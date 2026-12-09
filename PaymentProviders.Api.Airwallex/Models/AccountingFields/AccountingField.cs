using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Custom accounting field defining an additional accounting dimension for Airwallex Spend.</summary>
public class AccountingField
{
    /// <summary>Unique identifier of the accounting field.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Accounting field name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Airwallex display name for the accounting field.</summary>
    [JsonProperty("name_label")]
    public string? NameLabel { get; set; }

    /// <summary>Status of an Accounting resource used in Airwallex Spend.</summary>
    /// <seealso cref="AccountingResourceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Time at which the accounting field was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time at which the accounting field was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

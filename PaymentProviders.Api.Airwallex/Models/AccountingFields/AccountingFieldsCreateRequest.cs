using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountingFieldsCreateRequest
{
    /// <summary>Unique identifier for this request to ensure idempotency. Generate a random UUID to prevent accidental duplication.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Accounting field name. Must be one of <c>Custom field 1</c> through <c>Custom field 20</c>, inclusive. Values are case-sensitive.</summary>
    /// <seealso cref="AccountingFieldName"/>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Airwallex display name for the accounting field.</summary>
    [JsonProperty("name_label")]
    public string? NameLabel { get; set; }
}

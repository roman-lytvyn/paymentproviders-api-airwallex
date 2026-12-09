using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Charge
{
    /// <summary>Amount of the charge in <c>currency</c> specified in the request.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The time this charge was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) specified in the request.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Fee of the charge in <c>currency</c> specified in the request.</summary>
    [JsonProperty("fee")]
    public decimal? Fee { get; set; }

    /// <summary>Unique identifier for the charge.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Reason for the charge instruction specified in the request.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>User specified reference that will be displayed to the beneficiary specified in the request.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Unique request identifier specified in the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Short reference for support purposes.</summary>
    [JsonProperty("short_reference_id")]
    public string? ShortReferenceId { get; set; }

    /// <summary>Airwallex account unique identifier specified in the request.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Status of the charge. One of: <c>NEW</c>, <c>PENDING</c>,<c>SETTLED</c>,<c>SUSPENDED</c>, <c>FAILED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time this charge was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

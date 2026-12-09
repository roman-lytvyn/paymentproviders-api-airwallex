using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConnectedAccountTransfer
{
    /// <summary>Additional information about the transaction.</summary>
    [JsonProperty("additional_info")]
    public EmbeddedFinanceAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Amount of the transfer in <c>currency</c> specified in the request.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The time this transfer was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency (3-letter ISO-4217 code) specified in the request.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Airwallex account unique identifier specified in the request.</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>List of failure reason codes when status is FAILED.</summary>
    [JsonProperty("failure_reasons")]
    public List<string>? FailureReasons { get; set; }

    /// <summary>Fee of the transfer in <c>currency</c> specified in the request.</summary>
    [JsonProperty("fee")]
    public decimal? Fee { get; set; }

    /// <summary>Unique identifier for the transfer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Reason for the transfer instruction specified in the request.</summary>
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

    /// <summary>Status of the transfer. One of: <c>NEW</c>, <c>SETTLED</c>, <c>PENDING</c>, <c>SUSPENDED</c>, <c>FAILED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time this transfer was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

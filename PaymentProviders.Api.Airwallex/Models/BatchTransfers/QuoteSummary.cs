using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Summary of all transfer quotes in the batch. Quotes are consolidated based on currency pairs.</summary>
public class QuoteSummary
{
    /// <summary>The time this batch transfer's quote will expire.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The time this batch transfer last quoted.</summary>
    [JsonProperty("last_quoted_at")]
    public string? LastQuotedAt { get; set; }

    /// <summary>The quote details of the batch transfer.</summary>
    [JsonProperty("quotes")]
    public List<QuoteDetails>? Quotes { get; set; }

    /// <summary>Quote validity period in the request.</summary>
    /// <seealso cref="Validity"/>
    [JsonProperty("validity")]
    public string? Validity { get; set; }
}

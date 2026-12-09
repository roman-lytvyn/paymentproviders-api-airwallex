using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Agentic payment data for agent-initiated payments.</summary>
public class AgenticPaymentData
{
    /// <summary>The agent session ID the agentic payment token is bound to. Must match the session restriction established when the payment credential was tokenized.</summary>
    [JsonProperty("checkout_session_id")]
    public string? CheckoutSessionId { get; set; }

    /// <summary>Finalized shopper fulfillment selection(s).</summary>
    [JsonProperty("fulfillment")]
    public List<AgenticFulfillment>? Fulfillment { get; set; }
}

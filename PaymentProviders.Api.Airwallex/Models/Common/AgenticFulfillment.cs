using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>A fulfillment group — one or more line items sharing the same fulfillment method (type) and delivery destination within an agentic checkout session.</summary>
public class AgenticFulfillment
{
    /// <summary>The fulfillment group ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Line item IDs included in this fulfillment group.</summary>
    [JsonProperty("line_item_ids")]
    public List<string>? LineItemIds { get; set; }

    /// <summary>Identifier of the fulfillment destination selected by the agent (for example, a shipping address or pickup location) as defined by the merchant.</summary>
    [JsonProperty("selected_destination_id")]
    public string? SelectedDestinationId { get; set; }

    /// <summary>Identifier of the fulfillment option selected by the agent (for example, a specific shipping tier or pickup time slot) as defined by the merchant for the destination.</summary>
    [JsonProperty("selected_option_id")]
    public string? SelectedOptionId { get; set; }

    /// <summary>Fulfillment method type. Additional values may be introduced; handle unknown values gracefully.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}

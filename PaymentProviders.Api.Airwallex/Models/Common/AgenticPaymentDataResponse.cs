using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Fulfillment outcome recorded on the Payment Attempt for agent-initiated payments. Contains the finalized fulfillment selections confirmed during the agentic payment flow.</summary>
public class AgenticPaymentDataResponse
{
    /// <summary>List of fulfillment groups for this payment. Each group bundles one or more line items sharing the same fulfillment method and destination. Present only on payment attempts initiated via an agentic checkout flow.</summary>
    [JsonProperty("fulfillment")]
    public List<AgenticFulfillment>? Fulfillment { get; set; }
}

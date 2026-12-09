using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationRfiSession
{
    /// <summary>Airwallex account unique identifier.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>The current RFI request you are required to respond to.</summary>
    [JsonProperty("active_request")]
    public SimulationRfiRequest? ActiveRequest { get; set; }

    /// <summary>The list of RFI requests that have already been responded to.</summary>
    [JsonProperty("answered_requests")]
    public List<SimulationRfiRequest>? AnsweredRequests { get; set; }

    /// <summary>Timestamp the RFI was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier for the RFI.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of the RFI. Possible values: - <c>ACTION_REQUIRED</c>: Airwallex requires you to respond to the RFI request - <c>ANSWERED</c>: You have already responded to the RFI request and your response is being reviewed by Airwallex - <c>CLOSED</c>: The review is complete and no further information is required.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The sub type of RFI. For <c>TRANSACTION</c> RFI: - <c>TRANSACTION_MONITORING</c>: Internal transaction monitoring - <c>TRANSACTION_SCREENING</c>: Internal transaction screening - <c>BANKING_PARTNER_INQUIRY</c>: External banking partner inquiry.</summary>
    [JsonProperty("sub_type")]
    public string? SubType { get; set; }

    /// <summary>The type of RFI. Currently supports <c>KYC</c>, <c>KYC_ONGOING</c>, <c>CARDHOLDER</c>, <c>TRANSACTION</c>, <c>PAYMENT_ENABLEMENT</c> and <c>MERCHANT_RISK</c> types.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The latest timestamp the RFI was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}

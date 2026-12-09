using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationRfiRequestItem
{
    /// <summary>Response to the question.</summary>
    [JsonProperty("answer")]
    public SimulationRfiRequestItemResponse? Answer { get; set; }

    /// <summary>The supporting documents of the question.</summary>
    [JsonProperty("attachments")]
    public List<SimulationRfiSupportingDoc>? Attachments { get; set; }

    /// <summary>Additional description for this question.</summary>
    [JsonProperty("comment")]
    public string? Comment { get; set; }

    /// <summary>The description of the question.</summary>
    [JsonProperty("description")]
    public SimulationRfiRequestItemContent? Description { get; set; }

    /// <summary>Unique identifier for the question.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The unique coded value for the RFI scenario the question relates to. This field is used to support automation of RFI responses from the platform for well defined business requirements Possible values: - <c>PROOF_OF_ADDRESS</c> - <c>ID_COPY</c>.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>Information for the <c>LIVENESS</c> type questions.</summary>
    [JsonProperty("liveness")]
    public SimulationLiveness? Liveness { get; set; }

    /// <summary>In the case where a question is linked to a specific source (such as a cardholder) then the source will be specified.</summary>
    [JsonProperty("sources")]
    public List<SimulationRfiRequestItemSource>? Sources { get; set; }

    /// <summary>The title of the question.</summary>
    [JsonProperty("title")]
    public SimulationRfiRequestItemContent? Title { get; set; }

    /// <summary>The uploaded orders which are related to the transaction, only applicable for <c>TRANSACTION</c> RFI.</summary>
    [JsonProperty("uploaded_orders")]
    public List<SimulationUploadedOrder>? UploadedOrders { get; set; }
}

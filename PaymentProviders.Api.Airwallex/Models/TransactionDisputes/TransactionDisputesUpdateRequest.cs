using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TransactionDisputesUpdateRequest
{
    /// <summary>Additional information related to the dispute, such as relevant dates.</summary>
    [JsonProperty("additional_info")]
    public TransactionDisputesUpdateRequestAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>The disputed amount. This value can be updated only when dispute status = DRAFT. Once a dispute is submitted, this cannot be updated.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>A list of file id that contains the evidence for the dispute. The file id can be retrieved after uploading the supporting document via POST Upload a file.</summary>
    [JsonProperty("evidence_files")]
    public List<string>? EvidenceFiles { get; set; }

    /// <summary>The explanation on why the cardholder is disputing the transaction can be provided here.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The reason for raising the dispute. This value can be updated only when dispute status = DRAFT. Once a dispute is submitted, this cannot be updated.</summary>
    /// <seealso cref="Reason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>A unique request identifier specified by the client. Requests with the same request_id will be ignored. This allows requests to be replayed if the client is unsure of the outcome, e.g. due to network issues, system failures, etc.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}

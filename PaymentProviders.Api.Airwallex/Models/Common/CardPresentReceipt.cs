using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Data used for receipt printing of the transaction.</summary>
public class CardPresentReceipt
{
    /// <summary>Retrieval reference number of the transaction.</summary>
    [JsonProperty("retrieval_reference_number")]
    public string? RetrievalReferenceNumber { get; set; }

    /// <summary>System trace audit number of the transaction.</summary>
    [JsonProperty("system_trace_audit_number")]
    public string? SystemTraceAuditNumber { get; set; }

    /// <summary>Terminal verification result (EMV tag 95) of the transaction.</summary>
    [JsonProperty("terminal_verification_results")]
    public string? TerminalVerificationResults { get; set; }
}

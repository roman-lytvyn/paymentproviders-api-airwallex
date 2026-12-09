using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The file unique identifiers of support documents.</summary>
public class PaymentDisputesChallengeRequestSupportingDocuments
{
    /// <summary>The file IDs of customer communication. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("customer_communication_documents")]
    public List<string>? CustomerCommunicationDocuments { get; set; }

    /// <summary>The file IDs of customer signature. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("customer_signature_documents")]
    public List<string>? CustomerSignatureDocuments { get; set; }

    /// <summary>List of documents.</summary>
    [JsonProperty("documents")]
    public List<PaymentDisputesChallengeRequestSupportingDocumentsDocumentsItem>? Documents { get; set; }

    /// <summary>The file IDs of duplicate payment evidence. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("duplicate_charge_defense_documents")]
    public List<string>? DuplicateChargeDefenseDocuments { get; set; }

    /// <summary>The list of file IDs of other documents. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("other_documents")]
    public List<string>? OtherDocuments { get; set; }

    /// <summary>The file IDs of proof of delivery. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("proof_of_delivery_documents")]
    public List<string>? ProofOfDeliveryDocuments { get; set; }

    /// <summary>The file IDs of the receipt. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("receipt_documents")]
    public List<string>? ReceiptDocuments { get; set; }

    /// <summary>The file IDs of the refund policy. Applicable when stage is <c>CHARGEBACK</c>. Deprecated. Use <c>documents</c> instead.</summary>
    [JsonProperty("refund_policy_documents")]
    public List<string>? RefundPolicyDocuments { get; set; }
}

using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Evidence required when challenge_method is set to <c>AI_DISPUTE_AUTOMATION</c>.</summary>
public class PaymentDisputesChallengeRequestEvidence
{
    /// <summary>File unique identifiers of access activity files. Provide screenshots from your activity log that show the customer's on-site behaviour, such as login times or download timestamps. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("access_activity_file_ids")]
    public List<string>? AccessActivityFileIds { get; set; }

    /// <summary>File unique identifiers of authenticity proof files. Provide documentation that confirms your products are genuine and not counterfeit. This can include certificates, supplier invoices, or brand authorization letters. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("authenticity_proof_file_ids")]
    public List<string>? AuthenticityProofFileIds { get; set; }

    /// <summary>File unique identifiers of customer communication files. Provide copies of any emails, chat logs, or messages with the customer that show communication before or after the purchase. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("customer_communication_file_ids")]
    public List<string>? CustomerCommunicationFileIds { get; set; }

    /// <summary>Acquirer reference number of the duplicate transaction.</summary>
    [JsonProperty("duplicate_acquirer_reference_number")]
    public string? DuplicateAcquirerReferenceNumber { get; set; }

    /// <summary>Explanation of the duplicate transaction.</summary>
    [JsonProperty("duplicate_explanation")]
    public string? DuplicateExplanation { get; set; }

    /// <summary>File unique identifiers of duplicate payment files. Provide documents that show how this transaction differs from any potential duplicates. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("duplicate_payment_file_ids")]
    public List<string>? DuplicatePaymentFileIds { get; set; }

    /// <summary>Amount and currency of the duplicate transaction.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("duplicate_transaction_amount_currency")]
    public string? DuplicateTransactionAmountCurrency { get; set; }

    /// <summary>Creation date of the duplicate transaction.</summary>
    [JsonProperty("duplicate_transaction_created_at")]
    public string? DuplicateTransactionCreatedAt { get; set; }

    /// <summary>Description of the merchant's business model.</summary>
    [JsonProperty("merchant_business_model_description")]
    public string? MerchantBusinessModelDescription { get; set; }

    /// <summary>Date and time when the order was fulfilled.</summary>
    [JsonProperty("order_fulfilled_at")]
    public string? OrderFulfilledAt { get; set; }

    /// <summary>File unique identifiers of order fulfillment files. Provide screenshots of delivery confirmation or shipment tracking information that clearly show the order was successfully delivered. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("order_fulfillment_file_ids")]
    public List<string>? OrderFulfillmentFileIds { get; set; }

    /// <summary>File unique identifiers of order snapshot files. Provide screenshots of the customer's receipt or order confirmation page as evidence that the customer placed the order. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("order_snapshot_file_ids")]
    public List<string>? OrderSnapshotFileIds { get; set; }

    /// <summary>File unique identifiers of previous won disputes on same card. Provide evidence of any previous disputes that you won for transactions using the same card. This helps establish a history of legitimate transactions. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("previous_dispute_won_on_same_card_file_ids")]
    public List<string>? PreviousDisputeWonOnSameCardFileIds { get; set; }

    /// <summary>File unique identifiers of previous purchases of similar products. Provide proof of the customer's past purchases of similar items to show their history and relationship with your business. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("previous_purchase_similar_product_file_ids")]
    public List<string>? PreviousPurchaseSimilarProductFileIds { get; set; }

    /// <summary>File unique identifiers of product usage files. Provide evidence that the customer has used the product or service, such as a login record or usage timestamp. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("product_consumption_file_ids")]
    public List<string>? ProductConsumptionFileIds { get; set; }

    /// <summary>Description of the product.</summary>
    [JsonProperty("product_description")]
    public string? ProductDescription { get; set; }

    /// <summary>File unique identifiers of product snapshot files. Provide a screenshot of the product page or a photo of the item to show that the product matches its description. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("product_snapshot_file_ids")]
    public List<string>? ProductSnapshotFileIds { get; set; }

    /// <summary>File unique identifiers for your refund policy documents. Upload all documents that describe your refund policy. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("refund_policy_file_ids")]
    public List<string>? RefundPolicyFileIds { get; set; }

    /// <summary>URL of the refund policy page.</summary>
    [JsonProperty("refund_policy_url")]
    public string? RefundPolicyUrl { get; set; }

    /// <summary>File unique identifiers of user agreement files. Upload your user agreement forms that outline the terms and conditions for your customers. Supported file formats: JPG, PNG, WEBP and max 10MB size. Please use File Service to upload files.</summary>
    [JsonProperty("user_agreement_file_ids")]
    public List<string>? UserAgreementFileIds { get; set; }
}

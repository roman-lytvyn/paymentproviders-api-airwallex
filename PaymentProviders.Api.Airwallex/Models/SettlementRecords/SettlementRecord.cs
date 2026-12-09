using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SettlementRecord
{
    /// <summary>Unique identifier of your account in Airwallex.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>A unique number assigned to a card transaction as it moves through the payment flow. It can be used by banks to help trace a transaction if it appears to be missing. An ARN will be available for Visa and Mastercard charges.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Card category, such as consumer, commercial, if applicable.</summary>
    [JsonProperty("card_category")]
    public string? CardCategory { get; set; }

    /// <summary>Card funding type, such as credit, debit, prepaid, if applicable.</summary>
    [JsonProperty("card_funding")]
    public string? CardFunding { get; set; }

    /// <summary>Country the shopper's payment method was issued in, if applicable.</summary>
    [JsonProperty("card_issuing_or_shopper_country")]
    public string? CardIssuingOrShopperCountry { get; set; }

    /// <summary>Identifies what region the card transaction has been classified as, such as domestic, regional or international.</summary>
    [JsonProperty("card_transaction_region")]
    public string? CardTransactionRegion { get; set; }

    /// <summary>Unique identifier of the connected account related to this transaction under the Payments for Platforms model, if applicable.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Timestamp of when the financial transaction was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Email of the customer, if applicable.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Unique identifier of the customer in Airwallex, if applicable.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Name of the customer, if applicable.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Phone number of the customer, if applicable.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Transaction descriptor that is displayed to the shopper.</summary>
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    /// <summary>Dispute reason from the payment method provider. For more information, refer to https://www.airwallex.com/docs/payments/disputes/dispute-reason-codes.</summary>
    [JsonProperty("dispute_reason")]
    public string? DisputeReason { get; set; }

    /// <summary>Dispute reason code from the payment method provider. For more information, refer to https://www.airwallex.com/docs/payments/disputes/dispute-reason-codes.</summary>
    [JsonProperty("dispute_reason_code")]
    public string? DisputeReasonCode { get; set; }

    /// <summary>The latest status of the dispute. For more information on dispute statuses, refer to https://www.airwallex.com/docs/payments/manage-payments/disputes/handle-disputes-on-the-airwallex-web-app.</summary>
    [JsonProperty("dispute_status")]
    public string? DisputeStatus { get; set; }

    /// <summary>Exchange rate used for converting the transaction amount into the settlement amount.</summary>
    [JsonProperty("exchange_rate")]
    public decimal? ExchangeRate { get; set; }

    /// <summary>List of related fee records.</summary>
    [JsonProperty("fee_details_list")]
    public List<FeeRecord>? FeeDetailsList { get; set; }

    /// <summary>Amount of the total fees paid for the transaction in the settlement currency, exclusive of taxes.</summary>
    [JsonProperty("fees")]
    public decimal? Fees { get; set; }

    /// <summary>Amount of the transaction, converted into the settlement currency.</summary>
    [JsonProperty("gross_amount")]
    public decimal? GrossAmount { get; set; }

    /// <summary>Name of financial institution that the shopper's payment method was issued from, if applicable.</summary>
    [JsonProperty("issuing_or_originating_bank")]
    public string? IssuingOrOriginatingBank { get; set; }

    /// <summary>Unique identifier of the customer provided by you, if applicable. Maximum length is 64.</summary>
    [JsonProperty("merchant_customer_id")]
    public string? MerchantCustomerId { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Settlement Record. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Net amount of the transaction in the settlement currency, after subtracting the fees.</summary>
    [JsonProperty("net_amount")]
    public decimal? NetAmount { get; set; }

    /// <summary>Unique identifier from your order system associated with a payment intent.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Unique identifiers for payment attempt associated with this payment.</summary>
    [JsonProperty("payment_attempt_ids")]
    public List<string>? PaymentAttemptIds { get; set; }

    /// <summary>Time at which the payment intent was created.</summary>
    [JsonProperty("payment_created_time")]
    public string? PaymentCreatedTime { get; set; }

    /// <summary>Unique identifier for the payment intent.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Reference for the payment link input by your customer, if applicable.</summary>
    [JsonProperty("payment_link_reference")]
    public string? PaymentLinkReference { get; set; }

    /// <summary>The payment method used by the shopper for this transaction.</summary>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>Helps you identify the payment method, if applicable, for example: Card brand when Apple Pay or Google Pay are used: Visa, Mastercard, etc. Klarna: Pay Now, Pay Later, etc.</summary>
    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <summary>Unique identifier from your system associated to your request to Airwallex.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Timestamp of when the financial transaction was settled into your wallet.</summary>
    [JsonProperty("settled_at")]
    public string? SettledAt { get; set; }

    /// <summary>Unique identifier associated with the batch settlement.</summary>
    [JsonProperty("settlement_batch_id")]
    public string? SettlementBatchId { get; set; }

    /// <summary>Three-letter ISO code for the settlement currency of the transaction.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("settlement_currency")]
    public string? SettlementCurrency { get; set; }

    /// <summary>First line of the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_address")]
    public string? ShippingAddress { get; set; }

    /// <summary>City of the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_city")]
    public string? ShippingCity { get; set; }

    /// <summary>Country of the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_country")]
    public string? ShippingCountry { get; set; }

    /// <summary>Name on the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_name")]
    public string? ShippingName { get; set; }

    /// <summary>Postal code of the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_postal_code")]
    public string? ShippingPostalCode { get; set; }

    /// <summary>State of the shipping address associated with this transaction, if applicable.</summary>
    [JsonProperty("shipping_state")]
    public string? ShippingState { get; set; }

    /// <summary>Source object associated with the transaction.</summary>
    [JsonProperty("source_entity")]
    public string? SourceEntity { get; set; }

    /// <summary>Unique identifier for the payment attempt, payment consent, refund, or dispute.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>Unique identifier of the subscription related to this transaction, if applicable.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>Amount of the total taxes on fees paid for the transaction in the settlement currency.</summary>
    [JsonProperty("taxes_on_fees")]
    public decimal? TaxesOnFees { get; set; }

    /// <summary>Amount of the transaction.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }

    /// <summary>Three-letter ISO code for the original currency sent to Airwallex for the transaction.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>Unique identifier associated with the financial transaction.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>Categorisation of financial transactions. Possible values: <c>Payment</c>, <c>Payment Reserve Hold</c>, <c>Payment Reserve Release</c>, <c>Split</c>, <c>Split Reversal</c>, <c>Dispute</c>, <c>Dispute Reversal</c>, <c>Dispute Lost</c>, <c>Dispute Won</c>, <c>Pre Chargeback Accepted</c>, <c>Pre Chargeback Withdrawn</c>, <c>Refund Pre Chargeback Accepted</c>, <c>Refund Chargeback Received</c>, <c>Refund Chargeback Withdrawn</c>, <c>Refund</c>, <c>Refund Reversal</c>, <c>Refund Failure</c>, <c>Account Verification</c>, <c>Verification</c>.</summary>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }
}

using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PaymentDisputes.ListAsync</c>.</summary>
public class PaymentDisputesListOptions
{
    /// <summary>Optional Airwallex-assigned identifier of the connected account to filter by. Only applicable to platforms.</summary>
    public string? ConnectedAccountId { get; set; }

    /// <summary>The customer unique identifier of original payment.</summary>
    public string? CustomerId { get; set; }

    /// <summary>The customer name of original payment.</summary>
    public string? CustomerName { get; set; }

    /// <summary>The start time of created_at in ISO8601 format.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The start time of due_at in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromDueAt { get; set; }

    /// <summary>The start time of updated_at in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromUpdatedAt { get; set; }

    /// <summary>The order unique identifier of original payment.</summary>
    public string? MerchantOrderId { get; set; }

    /// <summary><c>0</c> or the BASE 64 encoded resource unique identifier of Payment Dispute and navigation direction to indicate the page should be returned. <c>0</c> is used by default for initial page.</summary>
    public string? Page { get; set; }

    /// <summary>Payment Dispute status.</summary>
    public string? PaymentIntentId { get; set; }

    /// <summary>The payment method type of original payment.</summary>
    public string? PaymentMethodType { get; set; }

    /// <summary>Payment Dispute reason code.</summary>
    public string? ReasonCode { get; set; }

    /// <summary>Number of Payment Disputes to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? Size { get; set; }

    /// <summary>Payment Dispute stage.</summary>
    public string? Stage { get; set; }

    /// <summary>Payment Dispute status.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of created_at in ISO8601 format.</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>The end time of due_at in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToDueAt { get; set; }

    /// <summary>The end time of updated_at in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToUpdatedAt { get; set; }

    /// <summary>The transaction type of the original transaction. Possible values: <c>PAYMENT</c>, <c>REFUND</c>.</summary>
    public string? TransactionType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("connected_account_id", ConnectedAccountId)
            .Add("customer_id", CustomerId)
            .Add("customer_name", CustomerName)
            .Add("from_created_at", FromCreatedAt)
            .Add("from_due_at", FromDueAt)
            .Add("from_updated_at", FromUpdatedAt)
            .Add("merchant_order_id", MerchantOrderId)
            .Add("page", Page)
            .Add("payment_intent_id", PaymentIntentId)
            .Add("payment_method_type", PaymentMethodType)
            .Add("reason_code", ReasonCode)
            .Add("size", Size)
            .Add("stage", Stage)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Add("to_due_at", ToDueAt)
            .Add("to_updated_at", ToUpdatedAt)
            .Add("transaction_type", TransactionType)
            .Values;
}

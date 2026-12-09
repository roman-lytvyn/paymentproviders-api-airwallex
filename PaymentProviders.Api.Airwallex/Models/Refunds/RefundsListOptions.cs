using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Refunds.ListAsync</c>.</summary>
public class RefundsListOptions
{
    /// <summary>Optional Airwallex-assigned identifier of the connected account to filter by. Only applicable to platforms.</summary>
    public string? ConnectedAccountId { get; set; }

    /// <summary>Refund currency.</summary>
    public string? Currency { get; set; }

    /// <summary>The start time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Refunds to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    /// <summary>Payment Attempt unique identifier of the Refunds.</summary>
    public string? PaymentAttemptId { get; set; }

    /// <summary>Payment Intent unique identifier of the Refunds.</summary>
    public string? PaymentIntentId { get; set; }

    /// <summary>Refund status.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> in ISO8601 format. The timestamp must include an explicit timezone (e.g. <c>Z</c> or <c>-04:00</c>).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("connected_account_id", ConnectedAccountId)
            .Add("currency", Currency)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("payment_attempt_id", PaymentAttemptId)
            .Add("payment_intent_id", PaymentIntentId)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

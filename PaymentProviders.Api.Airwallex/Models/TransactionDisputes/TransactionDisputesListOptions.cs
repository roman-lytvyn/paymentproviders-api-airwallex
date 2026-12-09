using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>TransactionDisputes.ListAsync</c>.</summary>
public class TransactionDisputesListOptions
{
    /// <summary>The unique identifier for the disputed card transaction event.</summary>
    public string? CardTransactionEventId { get; set; }

    /// <summary>The unique identifier for the disputed card transaction.</summary>
    public string? CardTransactionId { get; set; }

    /// <summary>The detailed status of the dispute life cycle between Airwallex and the card scheme.</summary>
    /// <seealso cref="TransactionDisputesListDetailedStatus"/>
    public string? DetailedStatus { get; set; }

    /// <summary>The minimum created_at, in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The minimum updated_at, in ISO8601 format (inclusive).</summary>
    public string? FromUpdatedAt { get; set; }

    /// <summary>Page bookmark to specify the position of page start.</summary>
    public string? Page { get; set; }

    /// <summary>Number of dispute per page.</summary>
    public long? PageSize { get; set; }

    /// <summary>The reason for raising the dispute. Learn more about the dispute reasons.</summary>
    /// <seealso cref="Reason"/>
    public string? Reason { get; set; }

    /// <summary>A value added for your internal reference.</summary>
    public string? Reference { get; set; }

    /// <summary>The latest status of the dispute. Learn more about the dispute statuses.</summary>
    /// <seealso cref="TransactionDisputesListStatus"/>
    public string? Status { get; set; }

    /// <summary>The maximum created_at, in ISO8601 format (exclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>The maximum updated_at, in ISO8601 format (exclusive).</summary>
    public string? ToUpdatedAt { get; set; }

    /// <summary>The party who updated the dispute.</summary>
    /// <seealso cref="UpdatedBy"/>
    public string? UpdatedBy { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("card_transaction_event_id", CardTransactionEventId)
            .Add("card_transaction_id", CardTransactionId)
            .Add("detailed_status", DetailedStatus)
            .Add("from_created_at", FromCreatedAt)
            .Add("from_updated_at", FromUpdatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("reason", Reason)
            .Add("reference", Reference)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Add("to_updated_at", ToUpdatedAt)
            .Add("updated_by", UpdatedBy)
            .Values;
}

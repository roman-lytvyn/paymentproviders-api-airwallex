using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Transfers.ListAsync</c>.</summary>
public class TransfersListOptions
{
    /// <summary>Batch transfer unique identifier.</summary>
    public string? BatchTransferId { get; set; }

    /// <summary>Beneficiary unique identifier.</summary>
    public string? BeneficiaryId { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call. The 30-day limit will be removed if <c>page</c> is present in the request. Passing page=0 on the very first page will override the 30 days default for null date ranges, enabling a complete search of the transfers.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page, defaultValue 2000.</summary>
    public long? PageSize { get; set; }

    /// <summary>Transfer <c>request_id</c>.</summary>
    public string? RequestId { get; set; }

    /// <summary>Transfer <c>short_reference_id</c>.</summary>
    public string? ShortReferenceId { get; set; }

    /// <summary>Status of the transfer.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    /// <summary>Transfer currency.</summary>
    public string? TransferCurrency { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("batch_transfer_id", BatchTransferId)
            .Add("beneficiary_id", BeneficiaryId)
            .Add("from_created_at", FromCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("request_id", RequestId)
            .Add("short_reference_id", ShortReferenceId)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Add("transfer_currency", TransferCurrency)
            .Values;
}

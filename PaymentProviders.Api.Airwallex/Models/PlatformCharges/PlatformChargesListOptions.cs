using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PlatformCharges.ListAsync</c>.</summary>
public class PlatformChargesListOptions
{
    /// <summary>Currency (3-letter ISO-4217 code).</summary>
    public string? Currency { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100, minimum 10, maximum 2000.</summary>
    public long? PageSize { get; set; }

    /// <summary>Charge <c>request_id</c>.</summary>
    public string? RequestId { get; set; }

    /// <summary>Airwallex account unique identifier.</summary>
    public string? Source { get; set; }

    /// <summary>Status of the charge, one of: <c>NEW</c>, <c>PENDING</c>, <c>SETTLED</c>,<c>SUSPENDED</c>, <c>FAILED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("currency", Currency)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("request_id", RequestId)
            .Add("source", Source)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

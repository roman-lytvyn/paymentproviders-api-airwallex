using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>GlobalAccounts.ListMandatesAsync</c>.</summary>
public class GlobalAccountsListMandatesOptions
{
    /// <summary>The start time of <c>created_at</c> (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number starts from 0, default value is 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page, default value is 50.</summary>
    public long? PageSize { get; set; }

    /// <summary>Status of the mandate, possible value should be <c>ACTIVE</c>, <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end time of <c>created_at</c> (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

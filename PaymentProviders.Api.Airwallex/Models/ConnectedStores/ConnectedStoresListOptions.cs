using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>ConnectedStores.ListAsync</c>.</summary>
public class ConnectedStoresListOptions
{
    /// <summary>The start time of created_at in ISO8601 format.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The number of the page. Starts from 0. Defaults to 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>The number of items returned per page. Defaults to 20.</summary>
    public long? PageSize { get; set; }

    /// <summary>The end time of created_at in ISO8601 format.</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

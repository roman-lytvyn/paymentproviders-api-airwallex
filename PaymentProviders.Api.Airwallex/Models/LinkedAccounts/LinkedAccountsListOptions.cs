using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>LinkedAccounts.ListAsync</c>.</summary>
public class LinkedAccountsListOptions
{
    /// <summary>The country where your Linked Account is located.</summary>
    public string? CountryCode { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive). If null, response will provide Linked Accounts created in the past 31 days.</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>The status of the Linked Account. One of <c>REQUIRES_ACTION</c>, <c>PROCESSING</c>, <c>SUCCEEDED</c>, <c>FAILED</c>, <c>SUSPENDED</c>.</summary>
    public string? Status { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive). If null, response will provide Linked Accounts created in the past 31 days.</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("country_code", CountryCode)
            .Add("from_created_at", FromCreatedAt)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("status", Status)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

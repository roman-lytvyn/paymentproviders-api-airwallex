using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Balances.ListHistoryAsync</c>.</summary>
public class BalancesListHistoryOptions
{
    /// <summary>The type of account to query. Supported values: <c>cash</c>, <c>yield</c>, <c>credit</c>.</summary>
    public string? AccountType { get; set; }

    /// <summary>The transaction currency in 3-letter ISO-4217 format.</summary>
    public string? Currency { get; set; }

    /// <summary>The start date (inclusive) of the date range during which balance activity occurred in your Wallet. Specify the date in ISO8601 format. If not specified, <c>from_post_at</c> defaults to 7 days before <c>to_post_at</c>.</summary>
    public string? FromPostAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of <c>page_after</c> (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of <c>page_before</c> (if not null) from the response to a subsequent call. Passing <c>page=0</c> will override the 7 day default for null date ranges, enabling a complete search of the Wallet balance records.</summary>
    public string? Page { get; set; }

    /// <summary>The page number of the page to be retrieved. Page numbers range from 0 to a maximum value of 10000.</summary>
    public long? PageNum { get; set; }

    /// <summary>A limit on the number of records to be returned on a page, between 10 and 2000. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>request_id from clients for the transaction.</summary>
    public string? RequestId { get; set; }

    /// <summary>The end date (exclusive) of the date range during which the balance activity occurred in your Wallet. Specify the date in ISO8601 format. Defaults to today if neither this field nor from_post_at are specified. If from_post_at is specified, then to_post_at defaults to 7 days after the from_post_at date.</summary>
    public string? ToPostAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("account_type", AccountType)
            .Add("currency", Currency)
            .Add("from_post_at", FromPostAt)
            .Add("page", Page)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("request_id", RequestId)
            .Add("to_post_at", ToPostAt)
            .Values;
}

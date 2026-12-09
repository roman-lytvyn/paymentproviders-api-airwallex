using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>RequestsForInformation.ListRfiAsync</c>.</summary>
public class RequestsForInformationListRfiOptions
{
    /// <summary>The end date of created_at in ISO8601 format (inclusive).</summary>
    public string? EndCreatedAt { get; set; }

    /// <summary>The start date of created_at in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>A limit on the number of records to be returned on a page, between 1 and 2000. The default is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>List of RFI status separated by <c>,</c>. One of <c>ACTION_REQUIRED</c>, <c>ANSWERED</c>, <c>CLOSED</c>.</summary>
    public IEnumerable<string>? Statuses { get; set; }

    /// <summary>List of RFI types separated by <c>,</c>. Currently only supports <c>KYC</c>, <c>KYC_ONGOING</c>, <c>CARDHOLDER</c>, <c>TRANSACTION</c> and <c>PAYMENT_ENABLEMENT</c> type.</summary>
    public IEnumerable<string>? Types { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("end_created_at", EndCreatedAt)
            .Add("from_created_at", FromCreatedAt)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .AddEach("statuses", Statuses)
            .AddEach("types", Types)
            .Values;
}

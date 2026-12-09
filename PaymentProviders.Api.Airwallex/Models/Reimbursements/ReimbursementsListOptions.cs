using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Reimbursements.ListAsync</c>.</summary>
public class ReimbursementsListOptions
{
    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items returned per page, between 1 and 100. The default is 100.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}

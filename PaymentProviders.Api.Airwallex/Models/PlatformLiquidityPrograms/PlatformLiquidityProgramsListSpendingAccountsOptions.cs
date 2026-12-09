using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>PlatformLiquidityPrograms.ListSpendingAccountsAsync</c>.</summary>
public class PlatformLiquidityProgramsListSpendingAccountsOptions
{
    /// <summary>Page marker to retrieve the previous or next page of results. Set this field to the value returned by <c>page_before</c> or <c>page_after</c> to retrieve the previous or next page, respectively.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items to return per page, range [10, 100], default to 10.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}

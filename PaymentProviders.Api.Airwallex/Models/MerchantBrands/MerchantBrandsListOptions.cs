using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>MerchantBrands.ListAsync</c>.</summary>
public class MerchantBrandsListOptions
{
    /// <summary>Merchant brand name to filter results.</summary>
    public string? Name { get; set; }

    /// <summary>Page marker used to retrieve the previous or next page of results. Set this field to the value returned by <c>page_before</c> or <c>page_after</c> to retrieve the previous or next page, respectively.</summary>
    public string? Page { get; set; }

    /// <summary>The number of items to return per page. Defaults to 100.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("name", Name)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}

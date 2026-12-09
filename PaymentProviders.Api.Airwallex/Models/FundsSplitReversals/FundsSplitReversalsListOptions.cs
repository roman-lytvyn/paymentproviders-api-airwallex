using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>FundsSplitReversals.ListAsync</c>.</summary>
public class FundsSplitReversalsListOptions
{
    /// <summary>Page number starting from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of Fund Split Reversals to be listed per page. Default value is 10. Maximum is 1000. The value greater than the maximum will be capped to the maximum.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Values;
}

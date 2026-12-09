using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Balances.ListCurrentAsync</c>.</summary>
public class BalancesListCurrentOptions
{
    /// <summary>The type of account to query. Supported values: <c>cash</c>, <c>yield</c>, <c>credit</c>.</summary>
    public string? AccountType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("account_type", AccountType)
            .Values;
}

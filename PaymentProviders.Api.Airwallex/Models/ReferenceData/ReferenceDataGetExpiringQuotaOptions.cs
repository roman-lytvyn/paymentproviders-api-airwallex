using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>ReferenceData.GetExpiringQuotaAsync</c>.</summary>
public class ReferenceDataGetExpiringQuotaOptions
{
    /// <summary>type.</summary>
    /// <seealso cref="ReferenceDataGetExpiringQuotaType"/>
    public string? Type { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("type", Type)
            .Values;
}

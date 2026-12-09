using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Cardholders.ListAsync</c>.</summary>
public class CardholdersListOptions
{
    /// <summary>Cardholder status.</summary>
    /// <seealso cref="CardholdersListCardholderStatus"/>
    public string? CardholderStatus { get; set; }

    /// <summary>Email address of the cardholder to filter by.</summary>
    public string? Email { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page, between 10 and 200. The default is 100.</summary>
    public long? PageSize { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("cardholder_status", CardholderStatus)
            .Add("email", Email)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Values;
}

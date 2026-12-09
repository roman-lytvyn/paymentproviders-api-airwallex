using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>Accounts.ListAsync</c>.</summary>
public class AccountsListOptions
{
    /// <summary>The status of the account.</summary>
    /// <seealso cref="AccountsListAccountStatus"/>
    public string? AccountStatus { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>The identifier that the platform uses to identify a merchant, usually a unique merchant identifier.</summary>
    public string? Identifier { get; set; }

    /// <summary>The metadata of the account. The value should be set in key:value format. (e.g., id:1).</summary>
    public string? Metadata { get; set; }

    /// <summary>Page number, starts from 0.</summary>
    public long? PageNum { get; set; }

    /// <summary>Number of results per page. Default value is 100, maximum 500.</summary>
    public long? PageSize { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("account_status", AccountStatus)
            .Add("from_created_at", FromCreatedAt)
            .Add("identifier", Identifier)
            .Add("metadata", Metadata)
            .Add("page_num", PageNum)
            .Add("page_size", PageSize)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}

using System.Collections.Generic;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Optional query parameters of <c>GlobalAccounts.ListAsync</c>.</summary>
public class GlobalAccountsListOptions
{
    /// <summary>Country of the global account (2-letter ISO 3166-2 country code).</summary>
    public string? CountryCode { get; set; }

    /// <summary>The start date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? FromCreatedAt { get; set; }

    /// <summary>Nickname of the global account.</summary>
    public string? NickName { get; set; }

    /// <summary>A bookmark for use in pagination to retrieve either the next page or the previous page of results. You can fetch the value for this identifier from the response of the previous API call. To retrieve the next page of results, pass the value of page_after (if not null) from the response to a subsequent call. To retrieve the previous page of results, pass the value of page_before (if not null) from the response to a subsequent call.</summary>
    public string? Page { get; set; }

    /// <summary>Number of results per page. Default value is 100.</summary>
    public long? PageSize { get; set; }

    /// <summary>Currency that was specified during Global Account creation.</summary>
    public string? RequiredFeaturesCurrency { get; set; }

    /// <summary>Status of the account.</summary>
    public string? Status { get; set; }

    /// <summary>Currency that is supported by the Global Account.</summary>
    public string? SupportedFeaturesCurrency { get; set; }

    /// <summary>The end date of <c>created_at</c> in ISO8601 format (inclusive).</summary>
    public string? ToCreatedAt { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AirwallexQuery.From(null)
            .Add("country_code", CountryCode)
            .Add("from_created_at", FromCreatedAt)
            .Add("nick_name", NickName)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("required_features.currency", RequiredFeaturesCurrency)
            .Add("status", Status)
            .Add("supported_features.currency", SupportedFeaturesCurrency)
            .Add("to_created_at", ToCreatedAt)
            .Values;
}
